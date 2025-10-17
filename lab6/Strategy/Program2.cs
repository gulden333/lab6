using System;
namespace lab6.Strategy;

    class Program2
    {
        static void Main()
        {
            var context = new DeliveryContext();

            Console.WriteLine("=== Расчет стоимости доставки (Strategy) ===");
            Console.WriteLine("Выберите тип доставки:");
            Console.WriteLine("1 - Стандартная");
            Console.WriteLine("2 - Экспресс");
            Console.WriteLine("3 - Международная");
            Console.WriteLine("4 - Ночная (Night) — на базе выбранной базовой стратегии + фикс. надбавка");
            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine()?.Trim();

            IShippingStrategy baseStrategy = choice switch
            {
                "1" => new StandardShippingStrategy(),
                "2" => new ExpressShippingStrategy(),
                "3" => new InternationalShippingStrategy(),
                // for "4" we'll ask base strategy below
                _ => null
            };

            if (choice == "4")
            {
                Console.WriteLine("Выберите базовую стратегию для ночной доставки:");
                Console.WriteLine("1 - Стандартная");
                Console.WriteLine("2 - Экспресс");
                Console.WriteLine("3 - Международная");
                Console.Write("Базовая стратегия (1/2/3): ");
                string baseChoice = Console.ReadLine()?.Trim();
                baseStrategy = baseChoice switch
                {
                    "1" => new StandardShippingStrategy(),
                    "2" => new ExpressShippingStrategy(),
                    "3" => new InternationalShippingStrategy(),
                    _ => null
                };
                if (baseStrategy == null)
                {
                    Console.WriteLine("Неверный выбор базовой стратегии. Выход.");
                    return;
                }
                // Можно задать размер надбавки пользователем или оставить по умолчанию
                Console.Write("Указать дополнительную плату за ночную доставку (по умолчанию 7): ");
                string surchargeInput = Console.ReadLine()?.Trim();
                decimal surcharge = 7m;
                if (!string.IsNullOrEmpty(surchargeInput))
                {
                    if (!decimal.TryParse(surchargeInput, out surcharge) || surcharge < 0)
                    {
                        Console.WriteLine("Некорректная надбавка. Используется значение по умолчанию 7.");
                        surcharge = 7m;
                    }
                }
                baseStrategy = new NightShippingStrategy(baseStrategy, surcharge);
            }
            else if (baseStrategy == null)
            {
                Console.WriteLine("Неверный выбор. Выход.");
                return;
            }

            // Считываем вес и расстояние с проверкой
            Console.Write("Введите вес посылки (кг): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal weight))
            {
                Console.WriteLine("Некорректный ввод веса. Выход.");
                return;
            }

            Console.Write("Введите расстояние доставки (км): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal distance))
            {
                Console.WriteLine("Некорректный ввод расстояния. Выход.");
                return;
            }

            try
            {
                context.SetShippingStrategy(baseStrategy);
                decimal cost = context.CalculateCost(weight, distance);
                Console.WriteLine($"Стоимость доставки: {cost:F2} (в условных единицах)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
