using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// Модель
public class CategoryItem
{
    public string Category { get; set; }
    public string Name { get; set; }

    public CategoryItem(string category, string name)
    {
        Category = category;
        Name = name;
    }
}

// Чтение файла
public class CategoryFileReader
{
    private string filePath = "file.data";

    // Формат строки: Category;Name
    public List<CategoryItem> ReadItems()
    {
        var items = new List<CategoryItem>();

        if (!File.Exists(filePath))
            return items;

        var lines = File.ReadAllLines(filePath);

        foreach (var line in lines)
        {
            var parts = line.Split(';');

            if (parts.Length == 2)
            {
                items.Add(new CategoryItem(parts[0], parts[1]));
            }
        }

        return items;
    }
}

// Обработка данных
public class CategoryProcessor
{
    private CategoryFileReader reader = new CategoryFileReader();

    // Подсчёт по категориям
    public Dictionary<string, int> CountByCategory()
    {
        var items = reader.ReadItems();

        var result = new Dictionary<string, int>();

        foreach (var item in items)
        {
            if (result.ContainsKey(item.Category))
                result[item.Category]++;
            else
                result[item.Category] = 1;
        }

        return result;
    }
}

// Точка входа
class Program
{
    static void Main()
    {
        var processor = new CategoryProcessor();

        var result = processor.CountByCategory();

        foreach (var pair in result)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
    }
}