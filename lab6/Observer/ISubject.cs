using System;
using System.Collections.Generic;
namespace lab6.NewDirectory1;

public interface ISubject
{
    void RegisterObserver(IObserver observer);
    void RemoveObserver(IObserver observer);
    void NotifyObservers();
}