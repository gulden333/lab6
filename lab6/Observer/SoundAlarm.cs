using System;
using System.Collections.Generic;
namespace lab6.NewDirectory1;

// Наблюдатель: звуковое оповещение (симуляция)
public class SoundAlarm : IObserver
{
    private readonly float _threshold;
    public SoundAlarm(float threshold) => _threshold = threshold;
    public void Update(float temperature)
    {
        if (temperature >= _threshold)
        {
            Console.WriteLine($"[ALARM] Температура {temperature}°C >= {_threshold}°C — запускается звуковое оповещение!");
        }
        else
        {
            Console.WriteLine($"[SoundAlarm] Температура {temperature}°C — в пределах нормы.");
        }
    }
}