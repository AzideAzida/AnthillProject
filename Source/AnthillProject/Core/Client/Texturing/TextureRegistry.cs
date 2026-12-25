using System.Collections;
using AnthillProject.Core.Client.Texturing.Textures;
using SkiaSharp;

namespace AnthillProject.Core.Client.Texturing;
public class TextureRegistry : ITextureRegistry{
    private readonly List<SKBitmap> Registry;
    private sealed class RegistryEnumerable : IEnumerable<ITexture>{
        public IEnumerator<ITexture> GetEnumerator() =>
            Registry.GetEnumerator();
        

        IEnumerator IEnumerable.GetEnumerator() =>
            GetEnumerator();
        
        private readonly List<ITexture> Registry;
        internal RegistryEnumerable(List<SKBitmap> registry){
            Registry = new List<ITexture>(registry.Count);
            for(int i = 0; i < registry.Count; i++){
                Registry.Add(new FreeTexture(i, registry[i]));
            }
        }
    }
    private readonly RegistryEnumerable RegistryEnumerableInstance;
    private readonly static SKBitmap DefaultTexture;
    static TextureRegistry(){
        DefaultTexture = new SKBitmap(2, 2);
        
        DefaultTexture.SetPixel(0, 0, SKColors.Black); DefaultTexture.SetPixel(1, 0, SKColors.Magenta);
        DefaultTexture.SetPixel(0, 1, SKColors.Black); DefaultTexture.SetPixel(1, 1, SKColors.Magenta);
    }
    public TextureRegistry(){
        Registry = [DefaultTexture];
        RegistryEnumerableInstance = new RegistryEnumerable(Registry);
    }
    public SKBitmap GetTextureFromHandle(int handle){
        if(handle < 0 || handle >= Registry.Count)
            return DefaultTexture;
        return Registry[handle];
    }

    
    public IEnumerable<ITexture> GetTextures() =>
        RegistryEnumerableInstance;

    public int TryRegisterBitmap(SKBitmap bitmap){
        var handle = Registry.Count;
        Registry.Add(bitmap);
        return handle;
    }
}