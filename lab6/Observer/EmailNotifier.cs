using System;
using System.Collections.Generic;
namespace lab6.NewDirectory1;

// Наблюдатель: email уведомление (симуляция)
public class EmailNotifier : IObserver
{
    private readonly string _email;
    public EmailNotifier(string email) => _email = email;
    public void Update(float temperature)
    {
        // Симуляция отправки письма
        Console.WriteLine($"Email to {_email}: Текущая температура = {temperature}°C (письмо отправлено)");
    }
}