using System;
using System.Collections.Generic;
namespace lab6.NewDirectory1;

public class WeatherStation : ISubject
{
    private readonly List<IObserver> _observers = new();
    private float _temperature;
    private bool _hasTemperature = false;

    public void RegisterObserver(IObserver observer)
    {
        if (observer == null) throw new ArgumentNullException(nameof(observer));
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void RemoveObserver(IObserver observer)
    {
        if (observer == null) throw new ArgumentNullException(nameof(observer));
        if (!_observers.Remove(observer))
        {
            Console.WriteLine("Попытка удалить наблюдателя, который не зарегистрирован. Игнорируется.");
        }
    }

    public void NotifyObservers()
    {
        foreach (var obs in _observers)
        {
            try
            {
                obs.Update(_temperature);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при уведомлении наблюдателя: {ex.Message}");
            }
        }
    }

    public void SetTemperature(float newTemperature)
    {
        // Валидация: допустим -100 .. +100
        if (newTemperature < -100f || newTemperature > 100f)
        {
            Console.WriteLine("Некорректное значение температуры. Ожидается от -100 до 100 °C.");
            return;
        }

        _temperature = newTemperature;
        _hasTemperature = true;
        Console.WriteLine($"\n[WeatherStation] Новая температура: {_temperature}°C");
        NotifyObservers();
    }

    public float GetTemperature()
    {
        if (!_hasTemperature) throw new InvalidOperationException("Температура ещё не установлена.");
        return _temperature;
    }
}
