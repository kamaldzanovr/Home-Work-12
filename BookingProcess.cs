using System;

public class BookingSystem
{
    public bool CheckAvailability(string date)
    {
        Console.WriteLine($"Проверка доступности площадки на {date}...");
        return true;
    }

    public bool ProcessPayment(double amount)
    {
        Console.WriteLine($"Запрос к платежному шлюзу на сумму {amount}...");
        if (amount > 0)
        {
            Console.WriteLine("Платеж прошел успешно.");
            return true;
        }
        return false;
    }

    public void StartBooking(string date, double price)
    {
        if (CheckAvailability(date))
        {
            if (ProcessPayment(price))
            {
                Console.WriteLine("Мероприятие успешно забронировано!");
            }
            else
            {
                Console.WriteLine("Ошибка: Оплата не прошла.");
            }
        }
        else
        {
            Console.WriteLine("Ошибка: Дата занята.");
        }
    }
}