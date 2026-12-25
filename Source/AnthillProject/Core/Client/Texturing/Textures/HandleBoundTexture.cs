using SkiaSharp;

namespace AnthillProject.Core.Client.Texturing.Textures;

//This pulls from the registry every time you get the texture.
//I recommend avoiding this because of performance concerns, but it can prove useful.
public sealed class HandleBoundTexture : ITexture{
    public int Handle{get;}
    public SKBitmap Bitmap => Game.TextureRegistry.GetTextureFromHandle(Handle);
    public HandleBoundTexture(int handle){
        Handle = handle;
    }
}