using AnthillProject.Core.Collections;

namespace AnthillProject.Core.Persistent;

//This will store data in memory instead of on disk.
//This is useful in testing scenarios, to improve speed and reduce unnecessary SSD wear.
//This will obviously use quite a bit of memory.
public class VolatileDataManager : IPersistentDataManager{
    [Serializable]
    public sealed class VolatileDataManagerException : Exception{
        internal VolatileDataManagerException(string message) : base(message){}
    }
    internal sealed class Dir{
        public readonly Dictionary<string, Dir> Dirs = new Dictionary<string, Dir>();
        public readonly Dictionary<string, byte[]> Files = new Dictionary<string, byte[]>();
    }
    internal readonly static Dir Root = new Dir();
    private static string[] GetPath(string path) =>
        path.Replace('\\', '/').Split('/');
    private static Dir GetDirectory(string[] path, string offchance){
        try{
            var current = Root;
            foreach(var i in path){
                current = current.Dirs[i];
            }
            return current;
        }
        catch(KeyNotFoundException){
            throw new VolatileDataManagerException($"Cannot get directory '{offchance}' because such path does not exist.");
        }
    }

    
    public string DataPath => "<VolatileDataManager>";

    public void CreateDirectory(string path){
        var arr = GetPath(path);
        var current = Root;
        int i = 0;
        void Check(){
            if(current.Files.ContainsKey(arr[i]))
                throw new VolatileDataManagerException($"Cannot create directory '{path}' because a file with the same name already exists.");
        }
        try{
            for(; i < arr.Length - 1; i++){
                Check();
                current = current.Dirs[arr[i]];
            }
        }
        catch(KeyNotFoundException){}

        for(; i < arr.Length; i++){
            Check();
            var dir = new Dir();
            if(current.Dirs.ContainsKey(arr[i]))
                throw new VolatileDataManagerException($"Cannot create directory '{path}' because a directory with the same path already exists.");
            current.Dirs.Add(arr[i], dir);
            current = dir;
        }
    }

    public void DeleteDirectory(string path, bool recursive){
        var arr = GetPath(path);
        var current = Root;
        int i = 0;
        void Check(){
            if(current.Files.ContainsKey(arr[i]))
                throw new VolatileDataManagerException($"Cannot delete directory '{path}' because a file with the same name already exists.");
        }
        try{
            for(; i < arr.Length - 1; i++){
                Check();
                current = current.Dirs[arr[i]];
            }
        }
        catch(KeyNotFoundException){
            throw new VolatileDataManagerException($"Cannot delete directory '{path}' because such path does not exist.");
        }

        Check();
        if(recursive && current.Dirs.Count != 0 && current.Files.Count != 0)
            throw new VolatileDataManagerException($"Cannot delete directory '{path}' because deletion is not recursive and directory is not empty.");

        current.Dirs.Remove(arr[i]);
    }

    public void DeleteFile(string path){
        var list = GetPath(path).ToList();
        var last = list.Count - 1;
        var file = list[last];
        list.RemoveAt(last);

        GetDirectory(list.ToArray(), string.Join('/', list)).Files.Remove(file);
    }

    public bool DirectoryExists(string path){
        try{
            GetDirectory(GetPath(path), "");
        }
        catch(VolatileDataManagerException){
            return false;
        }
        return true;
    }

    public IEnumerable<string> EnumerateDirectories(string path){
        IEnumerator<string> GetEnumerator(){
            foreach(var i in GetDirectory(GetPath(path), path).Dirs)
                yield return path + i.Key;
        }
        return new EnumerableFromEnumerator<string>(GetEnumerator());
    }
    

    public IEnumerable<string> EnumerateFiles(string path){
        IEnumerator<string> GetEnumerator(){
            foreach(var i in GetDirectory(GetPath(path), path).Files)
                yield return path + i.Key;
        }
        return new EnumerableFromEnumerator<string>(GetEnumerator());
    }

    public bool FileExists(string path){
        try{
            return GetDirectory(GetPath(path), path).Files.ContainsKey(path);
        }
        catch(VolatileDataManagerException){}
        return false;
    }

    public byte[] ReadFileAsBytes(string path){
        var list = GetPath(path).ToList();
        var last = list.Count - 1;
        var file = list[last];
        list.RemoveAt(last);

        return GetDirectory(list.ToArray(), string.Join('/', list)).Files[file];
    }

    public string ReadFileAsString(string path) =>
        System.Text.Encoding.Default.GetString(ReadFileAsBytes(path));
    

    public void WriteToFile(string path, string fileContents) =>
        WriteToFile(path, System.Text.Encoding.Default.GetBytes(fileContents));
    

    public void WriteToFile(string path, byte[] fileContents){
        var list = GetPath(path).ToList();
        var last = list.Count - 1;
        var file = list[last];
        list.RemoveAt(last);

        GetDirectory(list.ToArray(), string.Join('/', list)).Files[file] = fileContents;
    }
}