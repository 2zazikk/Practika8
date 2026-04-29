using System;
using System.IO;
using System.Linq;

public class FileManager
{
    // 1. Создание файла и запись текста
    public void CreateFile(string path, string content)
    {
        File.WriteAllText(path, content);
    }

    // 2. Удаление файла (с проверкой)
    public void DeleteFile(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Файл не существует", path);
        }

        File.Delete(path);
    }

    // 3. Копирование файла
    public void CopyFile(string source, string destination)
    {
        File.Copy(source, destination, true);
    }

    // 4. Перемещение файла
    public void MoveFile(string source, string destination)
    {
        File.Move(source, destination);
    }

    // 5. Переименование файла
    public void RenameFile(string oldPath, string newPath)
    {
        File.Move(oldPath, newPath);
    }

    // 6. Попытка записи в файл (можно использовать для проверки прав)
    public void TryWrite(string path, string content)
    {
        File.WriteAllText(path, content);
    }

    // 7. Удаление файлов по шаблону
    public void DeleteByPattern(string directory, string pattern)
    {
        var files = Directory.GetFiles(directory, pattern);

        foreach (var file in files)
        {
            File.Delete(file);
        }
    }

    // 8. Вывод списка файлов
    public void ListFiles(string directory)
    {
        var files = Directory.GetFiles(directory);

        foreach (var file in files)
        {
            Console.WriteLine(file);
        }
    }
}

public class FileInfoProvider
{
    // 1. Информация о файле
    public void GetInfo(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл не найден");
            return;
        }

        FileInfo file = new FileInfo(path);

        Console.WriteLine($"Размер: {file.Length} байт");
        Console.WriteLine($"Создан: {file.CreationTime}");
        Console.WriteLine($"Изменён: {file.LastWriteTime}");
    }

    // 2. Сравнение файлов по размеру
    public void CompareBySize(string file1, string file2)
    {
        FileInfo f1 = new FileInfo(file1);
        FileInfo f2 = new FileInfo(file2);

        if (f1.Length > f2.Length)
            Console.WriteLine($"{file1} больше");
        else if (f1.Length < f2.Length)
            Console.WriteLine($"{file2} больше");
        else
            Console.WriteLine("Файлы равны по размеру");
    }

    // 3. Проверка прав доступа (упрощённо)
    public void CheckAccess(string path)
    {
        try
        {
            using (FileStream fs = File.Open(path, FileMode.Open, FileAccess.ReadWrite))
            {
                Console.WriteLine("Есть доступ на чтение и запись");
            }
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет прав доступа");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}

// Демонстрация всех задач
class Program
{
    static void Main()
    {
        FileManager fm = new FileManager();
        FileInfoProvider info = new FileInfoProvider();

        string file = "ivanov.ii";
        string copy = "ivanov_copy.ii";

        // 1
        fm.CreateFile(file, "Hello file");

        // 2
        Console.WriteLine(File.Exists(file));

        // 3
        info.GetInfo(file);

        // 4
        fm.CopyFile(file, copy);
        Console.WriteLine(File.Exists(copy));

        // 5
        string moved = "new_folder/ivanov.ii";
        Directory.CreateDirectory("new_folder");
        fm.MoveFile(file, moved);

        // 6
        fm.RenameFile(moved, "familiya.io");

        // 7
        try
        {
            fm.DeleteFile("no_file.ii");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine(ex.Message);
        }

        // 8
        info.CompareBySize("familiya.io", copy);

        // 9
        fm.DeleteByPattern(Directory.GetCurrentDirectory(), "*.ii");

        // 10
        fm.ListFiles(Directory.GetCurrentDirectory());

        // 11
        try
        {
            File.WriteAllText("readonly.txt", "test");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Запись запрещена");
        }

        // 12
        info.CheckAccess("familiya.io");
    }
}