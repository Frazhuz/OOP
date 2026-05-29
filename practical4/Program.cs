namespace practical4;

internal sealed record Student(string Name, string Group, int Age);
internal sealed record Product(string Name, string Category, decimal Price);
internal sealed record Customer(int Id, string Name);
internal sealed record Order(int Id, int CustomerId, decimal Amount);

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        RunNumberFilteringAndSorting();
        RunStudentSelection();
        RunTemperatureAggregation();
        RunProductGrouping();
        RunCustomerOrderJoin();
    }

    private static void RunNumberFilteringAndSorting()
    {
        PrintHeader("1. Фильтрация и сортировка чисел > 5");

        int[] numbers = [3, 12, 5, 9, 1, 18, 7, 4, 11, 6];

        var result = numbers
            .Where(number => number > 5)
            .OrderBy(number => number)
            .ToList();

        Console.WriteLine($"Исходные числа: {string.Join(", ", numbers)}");
        Console.WriteLine($"Числа больше 5 по возрастанию: {string.Join(", ", result)}");
    }

    private static void RunStudentSelection()
    {
        PrintHeader("2. Студенты группы CS101 по возрасту");

        Student[] students =
        [
            new("Айсель Маммадова", "CS101", 19),
            new("Мурад Алиев", "CS102", 21),
            new("Василий Костин", "CS101", 18),
            new("Анна Васькина", "CS101", 22),
            new("Олег Буранов", "CS103", 20)
        ];

        var cs101Students = students
            .Where(student => student.Group == "CS101")
            .OrderBy(student => student.Age)
            .ToList();

        foreach (var student in cs101Students)
        {
            Console.WriteLine($"{student.Name,-20} группа: {student.Group}, возраст: {student.Age}");
        }
    }

    private static void RunTemperatureAggregation()
    {
        PrintHeader("3. Средняя и максимальная температура");

        double[] temperatures = [18.5, 21.2, 19.8, 24.1, 22.6, 20.3, 25.0];

        double averageTemperature = temperatures.Average();
        double maxTemperature = temperatures.Max();

        Console.WriteLine($"Температуры: {string.Join(", ", temperatures.Select(t => $"{t:F1}°C"))}");
        Console.WriteLine($"Средняя температура: {averageTemperature:F1}°C");
        Console.WriteLine($"Максимальная температура: {maxTemperature:F1}°C");
    }

    private static void RunProductGrouping()
    {
        PrintHeader("4. Товары по категориям: количество и средняя цена");

        Product[] products =
        [
            new("Ноутбук", "Электроника", 2800m),
            new("Мышь", "Электроника", 45m),
            new("Стол", "Мебель", 420m),
            new("Стул", "Мебель", 180m),
            new("Тетрадь", "Канцелярия", 6m),
            new("Ручка", "Канцелярия", 2m),
            new("Монитор", "Электроника", 900m)
        ];

        var categoryStats = products
            .GroupBy(product => product.Category)
            .Select(group => new
            {
                Category = group.Key,
                Count = group.Count(),
                AveragePrice = group.Average(product => product.Price)
            })
            .OrderByDescending(stats => stats.AveragePrice)
            .ToList();

        foreach (var stats in categoryStats)
        {
            Console.WriteLine($"{stats.Category,-12} количество: {stats.Count}, средняя цена: {stats.AveragePrice:F2}");
        }
    }

    private static void RunCustomerOrderJoin()
    {
        PrintHeader("5. Join клиентов и заказов");

        Customer[] customers =
        [
            new(1, "Антон"),
            new(2, "Олег"),
            new(3, "Василий"),
            new(4, "Ольга")
        ];

        Order[] orders =
        [
            new(101, 1, 1200m),
            new(102, 2, 3400m),
            new(103, 1, 4300m),
            new(104, 3, 7600m),
            new(105, 2, 2100m)
        ];

        var ordersWithCustomers = customers
            .Join(
                orders,
                customer => customer.Id,
                order => order.CustomerId,
                (customer, order) => new
                {
                    CustomerName = customer.Name,
                    OrderId = order.Id,
                    order.Amount
                })
            .OrderBy(item => item.CustomerName)
            .ThenBy(item => item.OrderId)
            .ToList();

        Console.WriteLine("Заказы клиентов:");
        foreach (var item in ordersWithCustomers)
        {
            Console.WriteLine($"Заказ #{item.OrderId}: клиент {item.CustomerName,-6} сумма {item.Amount:F2}");
        }

        var totalsByCustomer = customers
            .GroupJoin(
                orders,
                customer => customer.Id,
                order => order.CustomerId,
                (customer, customerOrders) => new
                {
                    customer.Name,
                    TotalAmount = customerOrders.Sum(order => order.Amount)
                })
            .OrderByDescending(item => item.TotalAmount)
            .ToList();

        Console.WriteLine();
        Console.WriteLine("Сумма заказов по клиентам:");
        foreach (var item in totalsByCustomer)
        {
            Console.WriteLine($"{item.Name,-6}: {item.TotalAmount:F2}");
        }

        Console.WriteLine();
        Console.WriteLine("Клиенты с суммой заказов > 5000:");
        foreach (var item in totalsByCustomer.Where(item => item.TotalAmount > 5000m))
        {
            Console.WriteLine($"{item.Name,-6}: {item.TotalAmount:F2}");
        }
    }

    private static void PrintHeader(string title)
    {
        Console.WriteLine();
        Console.WriteLine(title);
        Console.WriteLine(new string('-', title.Length));
    }
}
