using System;
using System.Collections.Generic;
namespace lab6.NewDirectory1;

public class DigitalBillboard : IObserver
{
    private readonly string _location;
    public DigitalBillboard(string location) => _location = location;
    public void Update(float temperature)
    {
        Console.WriteLine($"[Billboard {_location}] Отображение: {temperature}°C");
    }
}