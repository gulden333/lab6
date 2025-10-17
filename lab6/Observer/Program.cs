using System;
using System.Collections.Generic;
namespace lab6.NewDirectory1;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== WeatherStation (lab6) Demo ===");

        var station = new WeatherStation();

        var mobile = new MobileAppDisplay("WeatherMobile");
        var board = new DigitalBillboard("CenterSquare");
        var email = new EmailNotifier("user@example.com");
        var alarm = new SoundAlarm(30.0f); // тревога при >= 30°C

        station.RegisterObserver(mobile);
        station.RegisterObserver(board);
        station.RegisterObserver(email);
        station.RegisterObserver(alarm);

        // Тестовые обновления
        station.SetTemperature(25.0f);
        station.SetTemperature(30.5f);

        Console.WriteLine("\nУдаляем электронное табло и снова обновляем:");
        station.RemoveObserver(board);

        station.SetTemperature(28.0f);

        Console.WriteLine("\nПробуем удалить несуществующего наблюдателя:");
        station.RemoveObserver(board); // второй раз — не зарегистрирован, обработается

        Console.WriteLine("\nПытаемся установить некорректную температуру (200):");
        station.SetTemperature(200f); // валидация
    }
}
