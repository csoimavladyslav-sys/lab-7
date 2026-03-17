using System;
using System.Collections.Generic;

// ==========================================
// ЗАВДАННЯ №2: BankTerminal (Делегати vs Події)
// ==========================================
public class BankTerminal
{
    // Публічний делегат - вразливий до стороннього втручання
    public Action<int> OnMoneyWithdraw;

    // Подія - захищена (інкапсульована)
    public event Action<int> SecureMoneyWithdraw;

    public void PerformWithdrawal(int amount)
    {
        Console.WriteLine($"[Термінал] Обробка зняття {amount} грн...");
        
        // Виклик делегата
        OnMoneyWithdraw?.Invoke(amount);
        
        // Виклик події (можливий ТІЛЬКИ зсередини класу)
        SecureMoneyWithdraw?.Invoke(amount);
    }
}

// ==========================================
// ЗАВДАННЯ №3: Магазин (Predicate та Func)
// ==========================================
public class Product
{
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }

    public Product(string name, string category, decimal price)
    {
        Name = name;
        Category = category;
        Price = price;
    }

    public override string ToString() => $"{Name} ({Category}) - {Price} грн";
}

public class Store
{
    private List<Product> _products = new List<Product>();

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    // Метод, що приймає делегат Predicate як callback для фільтрації
    public List<Product> FilterProducts(Predicate<Product> filterCondition)
    {
        List<Product> filteredList = new List<Product>();
        foreach (var product in _products)
        {
            if (filterCondition(product)) // Виклик callback-функції
            {
                filteredList.Add(product);
            }
        }
        return filteredList;
    }
}

// ==========================================
// ГОЛОВНА ПРОГРАМА (Точка входу)
// ==========================================
public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== ЗАВДАННЯ №1: ЗАМИКАННЯ (CLOSURE) ===");
        List<Action> actions = new List<Action>();

        // Проблема: без локальної змінної лямбда захопить посилання на i, яке в кінці циклу = 6
        for (int i = 1; i <= 5; i++)
        {
            int localI = i; // ВИПРАВЛЕННЯ: Створюємо локальну копію змінної
            actions.Add(() => Console.Write(localI + " "));
        }
        
        foreach (var action in actions)
        {
            action.Invoke();
        }
        Console.WriteLine("\n");


        Console.WriteLine("=== ЗАВДАННЯ №2: ДЕЛЕГАТИ VS ПОДІЇ ===");
        BankTerminal terminal = new BankTerminal();

        // Підписка
        terminal.OnMoneyWithdraw += amount => Console.WriteLine($"СМС: Знято {amount} грн.");
        terminal.SecureMoneyWithdraw += amount => Console.WriteLine($"СМС (Безпечне): Знято {amount} грн.");

        // "Злом" публічного делегата:
        terminal.OnMoneyWithdraw = null; // Повне видалення підписників (ДОЗВОЛЕНО)
        terminal.OnMoneyWithdraw?.Invoke(9999); // Фейковий виклик ззовні (ДОЗВОЛЕНО)

        // Спроба "зламати" подію (розкоментування призведе до ПОМИЛОК КОМПІЛЯЦІЇ):
        // terminal.SecureMoneyWithdraw = null; // Помилка: можна використовувати лише += або -=
        // terminal.SecureMoneyWithdraw?.Invoke(9999); // Помилка: подію не можна викликати ззовні класу

        terminal.PerformWithdrawal(500);


        Console.WriteLine("\n=== ЗАВДАННЯ №3: ФІЛЬТРАЦІЯ ТОВАРІВ (Predicate) ===");
        Store store = new Store();
        store.AddProduct(new Product("Макбук", "Електроніка", 45000));
        store.AddProduct(new Product("Мишка", "Електроніка", 800));
        store.AddProduct(new Product("Стіл", "Меблі", 2500));
        store.AddProduct(new Product("Монітор", "Електроніка", 5000));
        store.AddProduct(new Product("М'яч", "Спорт", 300));

        Console.WriteLine("--> Товари, дорожчі за 1000:");
        var expensive = store.FilterProducts(p => p.Price > 1000);
        expensive.ForEach(p => Console.WriteLine(p));

        Console.WriteLine("\n--> Тільки 'Електроніка':");
        var electronics = store.FilterProducts(p => p.Category == "Електроніка");
        electronics.ForEach(p => Console.WriteLine(p));

        Console.WriteLine("\n--> Назва починається на 'М':");
        var startsWithM = store.FilterProducts(p => p.Name.StartsWith("М"));
        startsWithM.ForEach(p => Console.WriteLine(p));
    }
}