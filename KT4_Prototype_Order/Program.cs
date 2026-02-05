using System;

class Program
{
    static void Main()
    {
        // Исходный заказ
        Order originalOrder = new Order
        {
            OrderNumber = 1001,
            CustomerName = "Ivan Ivanov",
            TotalPrice = 2599.99m,
            DeliveryAddress = new Address
            {
                City = "Moscow",
                Street = "Lenina 10"
            }
        };

        Console.WriteLine("=== Оригинальный заказ ===");
        Console.WriteLine(originalOrder);

        // Клонируем заказ
        Order clonedOrder = originalOrder.Clone();
        clonedOrder.OrderNumber = 1002;
        clonedOrder.CustomerName = "Petr Petrov";
        clonedOrder.DeliveryAddress.Street = "Pushkina 25";

        Console.WriteLine("\n=== Клонированный заказ ===");
        Console.WriteLine(clonedOrder);

        // Проверяем оригинал
        Console.WriteLine("\n=== Проверка оригинала ===");
        Console.WriteLine(originalOrder);

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
