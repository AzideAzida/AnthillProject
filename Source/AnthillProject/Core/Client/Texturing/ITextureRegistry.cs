using SkiaSharp;
using AnthillProject.Core.Client.Texturing.Textures;

namespace AnthillProject.Core.Client.Texturing;
public interface ITextureRegistry{
    //If the specified handle does not exist, it should return a "default" texture with a handle of 0.
    SKBitmap GetTextureFromHandle(int handle);
    
    //This should return the handle.
    //If the texture is already registered, it should return the handle for the existing texture.
    int TryRegisterBitmap(SKBitmap bitmap);

    IEnumerable<ITexture> GetTextures();
}