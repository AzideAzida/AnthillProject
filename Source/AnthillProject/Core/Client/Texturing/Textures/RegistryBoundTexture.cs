using SkiaSharp;

namespace AnthillProject.Core.Client.Texturing.Textures;

//I recommend not using this if you don't know what you're doing.
public sealed class RegistryBoundTexture : ITexture{
    public int Handle{get;}
    public SKBitmap Bitmap{get;}
    
    public RegistryBoundTexture(SKBitmap bitmap){
        Handle = Game.TextureRegistry.TryRegisterBitmap(bitmap);
        Bitmap = bitmap;
    }
}