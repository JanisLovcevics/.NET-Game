using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Engine.Rendering;

class TextureCache : IDisposable
{
    private readonly Dictionary<string, Texture2D> _textures = new (StringComparer.OrdinalIgnoreCase);

    public Texture2D Load(
        string path, 
        TextureFilter filter = TextureFilter.Point,
        TextureWrap wrap = TextureWrap.Clamp)
    {
        string key = Path.IsPathRooted(path)
            ? Path.GetFullPath(path)
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, path));

        if (_textures.TryGetValue(key, out var cached))
            return cached;
        
        if (!File.Exists(key))
            throw new FileNotFoundException($"Texture has not been found: {key}", key);
        
        Texture2D texture = LoadTexture(key);
        if (texture.Id == 0)
            throw new InvalidOperationException($"Raylib could not load texture: {key}");
        
        SetTextureFilter(texture, filter);
        SetTextureWrap(texture, wrap);

        _textures[key] = texture;
        return texture;
    }

    public void UnloadAll()
    {
        foreach (var texture in _textures.Values)
            UnloadTexture(texture);
        
        _textures.Clear();
    }

    public void Dispose() => UnloadAll();
}