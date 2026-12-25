using SkiaSharp;

namespace AnthillProject.Core.Client.Texturing.Textures;

//Overall not the greatest idea, but necessary in some scenarios.
public class FreeTexture : ITexture{
    public int Handle{get;}
    public SKBitmap Bitmap{get;}
    public FreeTexture(int handle, SKBitmap bitmap){
        Handle = handle;
        Bitmap = bitmap;
    }
}