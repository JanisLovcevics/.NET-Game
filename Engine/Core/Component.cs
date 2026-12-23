using Engine.Rendering;
using Engine.Physics;

namespace Engine.Core;

class Component
{
    public GameObject Owner {get; internal set;} = null!;

    public bool IsEnabled {get; set;} = true;

    public RenderLayer RenderLayer {get; set;} = RenderLayer.Entities;
    public int OrderInLayer {get; set;} = 0;

    public virtual void OnAttach() {}
    public virtual void Start() {}
    public virtual void Update(float deltaTime) {}
    public virtual void Render(IRenderer renderer) {}
    public virtual void OnDestroy() {}

    public virtual void OnCollisionEnter(Collision2D collision) {}
    public virtual void OnCollisionExit(Collision2D collision) {}
    
    public virtual void OnTriggerEnter(Collision2D trigger) {}
    public virtual void OnTriggerExit(Collision2D trigger) {}
}