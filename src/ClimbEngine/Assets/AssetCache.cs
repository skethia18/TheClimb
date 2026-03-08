using Raylib_cs;

namespace ClimbEngine.Assets;

public class AssetCache : IDisposable
{
    private readonly Dictionary<string, Texture2D> _textures = new();
    private readonly Dictionary<string, Font> _fonts = new();

    public Texture2D GetTexture(string path)
    {
        if (!_textures.TryGetValue(path, out var texture))
        {
            texture = Raylib.LoadTexture(path);
            _textures[path] = texture;
        }
        return texture;
    }

    public Font GetFont(string path, int size)
    {
        string key = $"{path}:{size}";
        if (!_fonts.TryGetValue(key, out var font))
        {
            font = Raylib.LoadFontEx(path, size, null, 0);
            _fonts[key] = font;
        }
        return font;
    }

    public void Dispose()
    {
        foreach (var t in _textures.Values) Raylib.UnloadTexture(t);
        foreach (var f in _fonts.Values) Raylib.UnloadFont(f);
    }
}