using System;
using System.Collections.Generic;
namespace lab6.NewDirectory1;

// Наблюдатель: мобильное приложение
public class MobileAppDisplay : IObserver
{
    private readonly string _name;
    public MobileAppDisplay(string name) => _name = name;
    public void Update(float temperature)
    {
        Console.WriteLine($"{_name} (Mobile): тек. температура = {temperature}°C");
    }
}