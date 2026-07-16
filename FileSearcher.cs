namespace DelegatesAndEvents
{
    public class FileSearcher
    {
        // Событие, возникающее при нахождении файла.
        public event EventHandler<FileFoundEventArgs>? FileFound;

        public int FilesProcessed { get; private set; }
        public bool WasCancelled { get; private set; }

        public void Search(string directoryPath, string searchPattern = "*.*")
        {
            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException($"Каталог не найден: {directoryPath}");

            FilesProcessed = 0;
            WasCancelled = false;

            var files = Directory.EnumerateFiles(directoryPath, searchPattern, SearchOption.AllDirectories);

            foreach (var filePath in files)
            {
                var fileInfo = new FileInfo(filePath);
                var args = new FileFoundEventArgs(
                    filePath: fileInfo.FullName,
                    fileName: fileInfo.Name,
                    fileSize: fileInfo.Length
                );

                OnFileFound(args);

                FilesProcessed++;

                if (args.Cancel)
                {
                    WasCancelled = true;
                    Console.WriteLine($"[FileSearcher] Поиск отменён после файла: {fileInfo.Name}");
                    break;
                }
            }
        }

        protected virtual void OnFileFound(FileFoundEventArgs e)
        {
            FileFound?.Invoke(this, e);
        }
    }
}
