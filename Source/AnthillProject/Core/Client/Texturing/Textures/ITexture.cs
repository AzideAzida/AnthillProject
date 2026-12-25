using SkiaSharp;

namespace AnthillProject.Core.Client.Texturing.Textures;
public interface ITexture{
    int Handle{get;} 
    SKBitmap Bitmap{get;}
}