using SkiaSharp;

namespace AnthillProject.Core.Client.Texturing.Textures;
public sealed class DefaultTexture : ITexture{
    public int Handle => 0;

    public SKBitmap Bitmap{get;}
    public DefaultTexture(){
        Bitmap = Game.TextureRegistry.GetTextureFromHandle(0);
    }
}