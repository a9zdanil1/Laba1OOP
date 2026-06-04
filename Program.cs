using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

public class RgbaPixel : IEquatable<RgbaPixel>
{
    public int Red { get; }
    public int Green { get; }
    public int Blue { get; }
    public double Alpha { get; }

    public RgbaPixel(int red, int green, int blue, double alpha)
    {
        Red = Clamp(red, 0, 255);
        Green = Clamp(green, 0, 255);
        Blue = Clamp(blue, 0, 255);
        Alpha = Clamp(alpha, 0.0, 1.0);
    }

    private static int Clamp(int value, int min, int max)
    {
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }

    private static double Clamp(double value, double min, double max)
    {
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }

    public string ToHex()
    {
        return $"#{Red:X2}{Green:X2}{Blue:X2}";
    }

    public override string ToString()
    {
        return $"rgba({Red}, {Green}, {Blue}, {Alpha:0.##})";
    }

    public static RgbaPixel operator +(RgbaPixel a, RgbaPixel b)
    {
        return new RgbaPixel(
            a.Red + b.Red,
            a.Green + b.Green,
            a.Blue + b.Blue,
            a.Alpha + b.Alpha
        );
    }

    public static RgbaPixel operator -(RgbaPixel a, RgbaPixel b)
    {
        return new RgbaPixel(
            a.Red - b.Red,
            a.Green - b.Green,
            a.Blue - b.Blue,
            a.Alpha - b.Alpha
        );
    }

    public static RgbaPixel operator *(RgbaPixel a, RgbaPixel b)
    {
        return new RgbaPixel(
            a.Red * b.Red / 255,
            a.Green * b.Green / 255,
            a.Blue * b.Blue / 255,
            a.Alpha * b.Alpha
        );
    }

    public static RgbaPixel operator *(RgbaPixel a, double number)
    {
        return new RgbaPixel(
            (int)(a.Red * number),
            (int)(a.Green * number),
            (int)(a.Blue * number),
            a.Alpha * number
        );
    }

    public static RgbaPixel operator /(RgbaPixel a, double number)
    {
        if (number == 0)
            throw new DivideByZeroException("Нельзя делить пиксель на ноль.");

        return new RgbaPixel(
            (int)(a.Red / number),
            (int)(a.Green / number),
            (int)(a.Blue / number),
            a.Alpha / number
        );
    }

    public static bool operator ==(RgbaPixel? a, RgbaPixel? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;

        return a.Red == b.Red &&
               a.Green == b.Green &&
               a.Blue == b.Blue &&
               Math.Abs(a.Alpha - b.Alpha) < 0.0001;
    }

    public static bool operator !=(RgbaPixel? a, RgbaPixel? b)
    {
        return !(a == b);
    }

    public bool Equals(RgbaPixel? other)
    {
        return this == other;
    }

    public override bool Equals(object? obj)
    {
        return obj is RgbaPixel other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Red, Green, Blue, Alpha);
    }
}

public class Order
{
    public int Id { get; }
    public string CustomerName { get; }
    public decimal TotalAmount { get; }

    public Order(int id, string customerName, decimal totalAmount)
    {
        Id = id;
        CustomerName = customerName;
        TotalAmount = totalAmount;
    }

    public override string ToString()
    {
        return $"Order(Id={Id}, CustomerName={CustomerName}, TotalAmount={TotalAmount})";
    }
}

public interface IOrderRepository
{
    void Save(Order order);
    Order? GetById(int id);
    List<Order> GetAll();
}

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> orders = new List<Order>();

    public void Save(Order order)
    {
        orders.Add(order);
    }

    public Order? GetById(int id)
    {
        return orders.FirstOrDefault(order => order.Id == id);
    }

    public List<Order> GetAll()
    {
        return new List<Order>(orders);
    }
}

public class CsvOrderRepository : IOrderRepository
{
    private readonly string filePath;

    public CsvOrderRepository(string filePath)
    {
        this.filePath = filePath;
    }

    public void Save(Order order)
    {
        string line =
            order.Id + ";" +
            order.CustomerName + ";" +
            order.TotalAmount.ToString(CultureInfo.InvariantCulture);

        File.AppendAllText(filePath, line + Environment.NewLine);
    }

    public Order? GetById(int id)
    {
        return GetAll().FirstOrDefault(order => order.Id == id);
    }

    public List<Order> GetAll()
    {
        List<Order> orders = new List<Order>();

        if (!File.Exists(filePath))
            return orders;

        string[] lines = File.ReadAllLines(filePath);

        foreach (string line in lines)
        {
            string[] parts = line.Split(';');

            if (parts.Length == 3)
            {
                int id = int.Parse(parts[0]);
                string customerName = parts[1];
                decimal totalAmount = decimal.Parse(parts[2], CultureInfo.InvariantCulture);

                orders.Add(new Order(id, customerName, totalAmount));
            }
        }

        return orders;
    }
}

public class OrderService
{
    private readonly IOrderRepository repository;

    public OrderService(IOrderRepository repository)
    {
        this.repository = repository;
    }

    public void CreateOrder(Order order)
    {
        repository.Save(order);
    }

    public Order? GetOrderById(int id)
    {
        return repository.GetById(id);
    }

    public List<Order> GetAllOrders()
    {
        return repository.GetAll();
    }
}

public class TreeNode<T>
{
    public T Value { get; }
    public List<TreeNode<T>> Children { get; }

    public TreeNode(T value)
    {
        Value = value;
        Children = new List<TreeNode<T>>();
    }

    public void AddChild(TreeNode<T> child)
    {
        if (child == null)
            throw new ArgumentNullException(nameof(child));

        Children.Add(child);
    }

    public void Print(string indent = "")
    {
        Console.WriteLine(indent + Value);

        foreach (TreeNode<T> child in Children)
        {
            child.Print(indent + "  ");
        }
    }

    public int CountNodes()
    {
        int count = 1;

        foreach (TreeNode<T> child in Children)
        {
            count += child.CountNodes();
        }

        return count;
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №1");
        Console.WriteLine("ВАРИАНТ 3");
        Console.WriteLine();

        RunTask1();
        Console.WriteLine();

        RunTask2();
        Console.WriteLine();

        RunTask3();
    }

    static void RunTask1()
    {
        Console.WriteLine("ЗАДАНИЕ №1. RgbaPixel");
        Console.WriteLine("---------------------");

        RgbaPixel p1 = new RgbaPixel(255, 0, 0, 1);
        RgbaPixel p2 = new RgbaPixel(0, 0, 255, 0.5);

        Console.WriteLine("Создание объектов:");
        Console.WriteLine("p1 = " + p1);
        Console.WriteLine("p2 = " + p2);

        Console.WriteLine();
        Console.WriteLine("HEX-формат:");
        Console.WriteLine("p1 HEX = " + p1.ToHex());
        Console.WriteLine("p2 HEX = " + p2.ToHex());

        Console.WriteLine();
        Console.WriteLine("Арифметические операторы:");
        Console.WriteLine("p1 + p2 = " + (p1 + p2));
        Console.WriteLine("p1 - p2 = " + (p1 - p2));
        Console.WriteLine("p1 * p2 = " + (p1 * p2));
        Console.WriteLine("p2 * 2 = " + (p2 * 2));
        Console.WriteLine("p1 / 2 = " + (p1 / 2));

        Console.WriteLine();
        Console.WriteLine("Операторы сравнения:");
        Console.WriteLine("p1 == p2: " + (p1 == p2));
        Console.WriteLine("p1 != p2: " + (p1 != p2));

        Console.WriteLine();
        Console.WriteLine("Проверка clamp:");
        RgbaPixel p3 = new RgbaPixel(300, -20, 500, 2);
        Console.WriteLine("new RgbaPixel(300, -20, 500, 2) = " + p3);
        Console.WriteLine("p3 HEX = " + p3.ToHex());

        Console.WriteLine();
        Console.WriteLine("Проверка неизменяемости:");
        RgbaPixel result = p1 + p2;
        Console.WriteLine("result = " + result);
        Console.WriteLine("p1 после операции = " + p1);

        Console.WriteLine();
        Console.WriteLine("Проверка деления на ноль:");
        try
        {
            Console.WriteLine(p1 / 0);
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }

    static void RunTask2()
    {
        Console.WriteLine("ЗАДАНИЕ №2. Адаптер и порт");
        Console.WriteLine("--------------------------");

        Console.WriteLine("Хранение в памяти:");

        IOrderRepository memoryRepository = new InMemoryOrderRepository();
        OrderService memoryService = new OrderService(memoryRepository);

        memoryService.CreateOrder(new Order(1, "Ivan", 1500));
        memoryService.CreateOrder(new Order(2, "Petr", 2700));

        Console.WriteLine("Получение заказа по Id = 1:");
        Console.WriteLine(memoryService.GetOrderById(1));

        Console.WriteLine("Список всех заказов:");
        foreach (Order order in memoryService.GetAllOrders())
        {
            Console.WriteLine(order);
        }

        Console.WriteLine();
        Console.WriteLine("Хранение в CSV-файле:");

        string filePath = "orders.csv";

        if (File.Exists(filePath))
            File.Delete(filePath);

        IOrderRepository csvRepository = new CsvOrderRepository(filePath);
        OrderService csvService = new OrderService(csvRepository);

        csvService.CreateOrder(new Order(3, "Alex", 3400));
        csvService.CreateOrder(new Order(4, "Maria", 5200));

        Console.WriteLine("Получение заказа по Id = 3:");
        Console.WriteLine(csvService.GetOrderById(3));

        Console.WriteLine("Список всех заказов из CSV:");
        foreach (Order order in csvService.GetAllOrders())
        {
            Console.WriteLine(order);
        }
    }

    static void RunTask3()
    {
        Console.WriteLine("ЗАДАНИЕ №3. Дерево");
        Console.WriteLine("------------------");

        TreeNode<string> root = new TreeNode<string>("Root");

        TreeNode<string> child1 = new TreeNode<string>("Child 1");
        TreeNode<string> child2 = new TreeNode<string>("Child 2");

        TreeNode<string> child11 = new TreeNode<string>("Child 1.1");
        TreeNode<string> child12 = new TreeNode<string>("Child 1.2");

        TreeNode<string> child21 = new TreeNode<string>("Child 2.1");
        TreeNode<string> child211 = new TreeNode<string>("Child 2.1.1");

        root.AddChild(child1);
        root.AddChild(child2);

        child1.AddChild(child11);
        child1.AddChild(child12);

        child2.AddChild(child21);
        child21.AddChild(child211);

        Console.WriteLine("Вывод дерева:");
        root.Print();

        Console.WriteLine();
        Console.WriteLine("Количество узлов в дереве:");
        Console.WriteLine(root.CountNodes());
    }
}