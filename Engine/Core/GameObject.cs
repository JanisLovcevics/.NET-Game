using Engine.Rendering;
using Engine.Physics;

namespace Engine.Core;

class GameObject
{
    public string Name {get; set;}
    public Transform Transform {get; internal set;} = null!;
    public bool IsActive {get; set;} = true;
    public bool IsDestroyed {get; private set;}
    public Scene? Scene {get; internal set;}

    public bool IsActiveHierarchy
    {
        get
        {
            if (!IsActive || IsDestroyed) return false;
            var parentTransform = GetComponent<Transform>()?.Parent;
            return parentTransform == null || parentTransform.Owner.IsActiveHierarchy;
        }
    }

    private readonly List<Component> _components = new ();
    private readonly List<Component> _pendingStart = new ();

    public IReadOnlyList<Component> Components => _components;

    public GameObject(Scene scene, string name = "GameObject")
    {
        Scene = scene;
        Name = name;
    }

    public T AddComponent<T>(T component) where T : Component
    {
        component.Owner = this;
        _components.Add(component);
        _pendingStart.Add(component);
        component.OnAttach();
        return component;
    }

    public T AddComponent<T>() where T : Component, new() => AddComponent(new T());
    
    public T AddComponent<T>(Action<T> configure) where T : Component, new()
    {
        var component = AddComponent(new T());
        configure(component);
        return component;
    }

    public T? GetComponent<T>() where T : class
    {
        for (int i = 0; i < _components.Count; i++)
        {
            if (_components[i] is T match)
            {
                return match;
            }
        }
        return null;
    }

    public bool RemoveComponent<T>() where T : Component
    {
        var component = GetComponent<T>();
        if(component == null) return false;

        component.OnDestroy();
        _components.Remove(component);
        _pendingStart.Remove(component);
        return true;
    }

    public void Update(float deltaTime)
    {
        if(!IsActiveHierarchy) return;

        if (_pendingStart.Count > 0)
        {
            for (int i = 0; i < _pendingStart.Count; i++)
                _pendingStart[i].Start();
            _pendingStart.Clear();
        }

        for (int i = 0; i < _components.Count; i++)
        {
            if(_components[i].IsEnabled)
                _components[i].Update(deltaTime);
        }
    }

    public void Render(IRenderer renderer)
    {
        if (!IsActiveHierarchy) return;

        for (int i = 0; i < _components.Count; i++)
        {
            if (_components[i].IsEnabled)
                _components[i].Render(renderer);
        }
    }

    public void Destroy()
    {
        if (IsDestroyed) return;
        IsDestroyed = true;

        for (int i = _components.Count - 1; i >= 0; i--)
            _components[i].OnDestroy();
        
        _components.Clear();
        _pendingStart.Clear();
    }

    internal void NotifyCollisionEnter(Collision2D collision)
    {
        if (!IsActiveHierarchy) return;
        for (int i = 0; i < _components.Count; i++)
            if(_components[i].IsEnabled)
                _components[i].OnCollisionEnter(collision);
    }
    internal void NotifyCollisionExit(Collision2D collision)
    {
        if (!IsActiveHierarchy) return;
        for (int i = 0; i < _components.Count; i++)
            if(_components[i].IsEnabled)
                _components[i].OnCollisionExit(collision);
    }
    internal void NotifyTriggerEnter(Collision2D collision)
    {
        if (!IsActiveHierarchy) return;
        for (int i = 0; i < _components.Count; i++)
            if(_components[i].IsEnabled)
                _components[i].OnTriggerEnter(collision);
    }
    internal void NotifyTriggerExit(Collision2D collision)
    {
        if (!IsActiveHierarchy) return;
        for (int i = 0; i < _components.Count; i++)
            if(_components[i].IsEnabled)
                _components[i].OnTriggerExit(collision);
    }
}