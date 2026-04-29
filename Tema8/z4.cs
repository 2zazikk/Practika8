using System;
using System.IO;

// Логгер в CSV
public class CsvLogger
{
    private string logFile = "log.csv";

    public CsvLogger()
    {
        // создаём файл с заголовком, если его нет
        if (!File.Exists(logFile))
        {
            File.WriteAllText(logFile, "Time,EventType,FilePath\n");
        }
    }

    public void Log(string eventType, string path)
    {
        string line = $"{DateTime.Now},{eventType},{path}";
        File.AppendAllText(logFile, line + Environment.NewLine);
    }
}

// Мониторинг файлов
public class FileMonitor
{
    private FileSystemWatcher watcher;
    private CsvLogger logger = new CsvLogger();

    public FileMonitor(string path)
    {
        watcher = new FileSystemWatcher(path);

        watcher.NotifyFilter = NotifyFilters.FileName
                              | NotifyFilters.LastWrite
                              | NotifyFilters.CreationTime
                              | NotifyFilters.Size;

        watcher.Created += OnChanged;
        watcher.Changed += OnChanged;
        watcher.Deleted += OnChanged;
        watcher.Renamed += OnRenamed;
    }

    public void Start()
    {
        watcher.EnableRaisingEvents = true;
        Console.WriteLine("Мониторинг запущен...");
    }

    private void OnChanged(object sender, FileSystemEventArgs e)
    {
        logger.Log(e.ChangeType.ToString(), e.FullPath);
    }

    private void OnRenamed(object sender, RenamedEventArgs e)
    {
        logger.Log("Renamed", $"{e.OldFullPath} -> {e.FullPath}");
    }
}

// Точка входа
class Program
{
    static void Main()
    {
        string folder = Directory.GetCurrentDirectory();

        FileMonitor monitor = new FileMonitor(folder);
        monitor.Start();

        Console.WriteLine("Нажмите Enter для выхода...");
        Console.ReadLine();
    }
}