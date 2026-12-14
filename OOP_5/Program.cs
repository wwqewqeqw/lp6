using System;
using System.Collections.Generic;
//10.12 1дз
//abstract class Document
//{
//    public string Author { get; set; }
//    public abstract void Render();
//}

//class TextDocument : Document
//{
//    public string Content { get; set; }
//    public override void Render() => Console.WriteLine($"{Author}: {Content}");
//}

//class ImageDocument : Document
//{
//    public string Resolution { get; set; }
//    public override void Render() => Console.WriteLine($"{Author}: Изображение ({Resolution})");
//}

//class Program
//{
//    static void Main()
//    {
//        var docs = new List<Document>
//        {
//            new TextDocument { Author = "Иван", Content = "Привет, мир!" },
//            new ImageDocument { Author = "Анна", Resolution = "1920x1080" }
//        };

//        foreach (var doc in docs)
//            doc.Render();
//    }
//}

//10.12 2дз
//class CacheService
//{
//    private static CacheService _instance = new CacheService();
//    private Dictionary<string, object> _cache = new Dictionary<string, object>();

//    private CacheService() { }

//    public static CacheService Instance => _instance;

//    public void Add(string key, object value) => _cache[key] = value;

//    public object? Get(string key) => _cache.ContainsKey(key) ? _cache[key] : null;
//}

//class Program
//{
//    static void Main()
//    {
//        var cache1 = CacheService.Instance;
//        var cache2 = CacheService.Instance;

//        cache1.Add("User", "Иван");
//        Console.WriteLine(cache2.Get("User"));
//        Console.WriteLine(object.ReferenceEquals(cache1, cache2));
//    }
//}


// 10.12 3дз
// Обобщение (generic) - Параментер типа, позволяющий 
// работать с известными типами <T>

// Ограничение обобщеного параметра - where  инструкция, какие типы
// допускаются в параметр типа 

// Ссылочный тип - классы, интерфейсы, делегаты, массивы 
// переменные которые хранят не значения, а ссылки на объект

// Тип значения - Это все структуры stuct, примитивы - int, double, bool, char.
// Перечисления - enum, а так же record struct

// Nullable reference types - механизм анализа потока.

public abstract class Autor
{
    public int Id { get; set; }
    public override string ToString()
    {
        return ($"{GetType().Name} #{Id}");
    }
}
public class Player : Autor
{
    public string Username { get; set; } = "Безымяный";
}
public class  Item : Autor
{
    public string Title { get; set; } = "Предмет";
}

public struct Coordunate
{
    public int X;
    public int Y;
}

public class Repository<T> where T : Autor
    //Объявляем обощеный (generic) класс
    //Храним объекты любого типа, обязательно должен быть клвссом Autor
    //Можем обращаться к свойством Autor 
{
    private readonly Dictionary<int, T> _items = new Dictionary<int, T>();
    //readonly-поле: присвоить можно только в клнструкторе или при объявлений
    //Приватное поле - словарь, где ключ - int (будет хранить Id автора)

    public void Add(T item)
    {
        //Проверка на null возможна, потому что Т - ссылочный тип 
        if (item == null)
            throw new ArgumentException(nameof(item));
        //throw - оператор, который запускает механизм исключений 
        //nameof - указае на имя переменой параметра 
        // Это генерация исключения ArrgumentException с именем параметра
        // через nameof - стадартная валидация аргументов в C#
        _items[item.Id] = item;
        //Кладёт автора в словарь: ключ - его Id
        //Это индексатор словаря: если автора с таким Id ещё
        //нет - он добавляется; если уже есть - старое значения молча перезапишется новым
    }
    public bool TryGet(int id, out T result)
    {
        return _items.TryGetValue(id, out result);
        //TryGetValue(id, out result) - это безапасный способ достать значение за Dictionary
    }
    //as - безопасное применение типа. Компиляра разришает его потому что гарантированый ссылочный характер T
    public Tsub FindAs<Tsub>(int id) where Tsub : class
    {
        if (_items.TryGetValue(id, out T found))
        {
            return found as Tsub;//Вернет null, приведение невозможно 
        }
        return null;
    }
    //Явный контракт метод модет вернуть null - поэтому T?
    public T? FindOrNull(int id)
    {
        return _items.TryGetValue(id, out T found) ? found : null;
    }
    public int Count => _items.Count;
}

public static class Program
{ 
   public static void Main()
    {
        //1. Подставляет классы - всё работает 
        var players = new Repository<Player>();
        players.Add(new Player {Id = 1, Username = "ShadowFox" });
        players.Add(new Player { Id = 2, Username = "ByteWizard" });

        var items = new Repository<Item>();
        items.Add(new Item { Id = 10, Title = "Плазменый резак" });

        //2.TryGet out-параметр заполняется только при успехе
        if (players.TryGet(1, out Player player));
        Console.WriteLine($"Найден {player} ({player.Username})");

        //3.FindOurNull - метод говорит что модет вернуть null 
        //поэтому компилятор требует проверки перед использованием 
        Player? maybe = players.FindOrNull(90);
        Console.WriteLine(maybe is null ? "Игрок не найден" : maybe.Username);

        //4. Find - демострирует оператора as внутри дженерика 
        Item? item = items.FindAs<Item>(10);
        Console.WriteLine(item != null ? $"Предмет: {item.Title}" : "Не тот тип");
    }

}
