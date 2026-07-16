namespace DelegatesAndEvents
{
    public class FileFoundEventArgs(string filePath, string fileName, long fileSize) : EventArgs
    {
        public string FilePath { get; } = filePath;
        public string FileName { get; } = fileName;
        public long FileSize { get; } = fileSize;

        public bool Cancel { get; set; }
    }
}
