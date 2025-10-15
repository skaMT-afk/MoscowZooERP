using Microsoft.Extensions.DependencyInjection;
                using Zoo.Domain.Abstractions;
                using Zoo.Domain.Animals;
                using Zoo.Domain.Core;
                using Zoo.Domain.Vet;
                using Zoo.Infrastructure.DI;
                using Zoo.Infrastructure.Vet.Policies;
                using Zoo.Domain.Things;

                var services = new ServiceCollection()
                    .AddZoo(sp => new AlwaysHealthyPolicy()) 
                    .BuildServiceProvider();

                var zoo = services.GetRequiredService<IZoo>();

                zoo.AddInventory(new Table("Feeding Table", 1001));
                zoo.AddInventory(new Computer("Admin PC", 2001));

                // меню
                while (true)
                {
                    Console.WriteLine("Московский Зоопарк — меню:");
                    Console.WriteLine("1. Принять новое животное");
                    Console.WriteLine("2. Показать отчет по количеству животных");
                    Console.WriteLine("3. Общий расход еды (кг/день)");
                    Console.WriteLine("4. Животные для контактного зоопарка");
                    Console.WriteLine("5. Инвентаризационные объекты");
                    Console.WriteLine("0. Выход");
                    Console.Write("Ваш выбор: ");
                    var input = Console.ReadLine();
                    Console.WriteLine();

                    switch (input)
                    {
                        case "1":
                            AcceptAnimal(zoo);
                            break;
                        case "2":
                            Console.WriteLine($"Всего животных: {zoo.Animals.Count}");
                            foreach (var a in zoo.Animals)
                                Console.WriteLine($"- {a} еда: {a.Food} кг/день");
                            Console.WriteLine();
                            break;
                        case "3":
                            Console.WriteLine($"Общий расход еды: {zoo.TotalDailyFoodKg()} кг/день");
                            Console.WriteLine();
                            break;
                        case "4":
                            var petting = zoo.PettingZooCandidates().ToList();
                            if (petting.Count == 0) Console.WriteLine("Нет подходящих травоядных с уровнем доброты > 5.");
                            foreach (var h in petting)
                                Console.WriteLine($"- {h} доброта: {h.Kindness}");
                            Console.WriteLine();
                            break;
                        case "5":
                            foreach (var item in zoo.InventoryItems())
                                Console.WriteLine($"- {item.Name} (#{item.Number})");
                            Console.WriteLine();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Неизвестная команда.");
                            break;
                    }
                }

                static void AcceptAnimal(IZoo zoo)
                {
                    Console.Write("Вид (monkey/rabbit/tiger/wolf): ");
                    var kind = Console.ReadLine()?.Trim().ToLowerInvariant();

                    Console.Write("Кличка: ");
                    var name = Console.ReadLine() ?? "Безымянный";

                    Console.Write("Инвентарный номер (целое > 0): ");
                    if (!int.TryParse(Console.ReadLine(), out var number) || number <= 0)
                    {
                        Console.WriteLine("Неверный номер.");
                        return;
                    }

                    Console.Write("Еда (кг/день): ");
                    if (!int.TryParse(Console.ReadLine(), out var food) || food < 0)
                    {
                        Console.WriteLine("Неверное значение еды.");
                        return;
                    }

                    Animal animal;
                    if (kind == "monkey" || kind == "rabbit")
                    {
                        Console.Write("Доброта (0..10): ");
                        if (!int.TryParse(Console.ReadLine(), out var kindness) || kindness < 0 || kindness > 10)
                        {
                            Console.WriteLine("Неверная доброта.");
                            return;
                        }
                        animal = kind == "monkey"
                            ? new Monkey(name, number, food, kindness)
                            : new Rabbit(name, number, food, kindness);
                    }
                    else if (kind == "tiger")
                    {
                        animal = new Tiger(name, number, food);
                    }
                    else if (kind == "wolf")
                    {
                        animal = new Wolf(name, number, food);
                    }
                    else
                    {
                        Console.WriteLine("Неизвестный вид.");
                        return;
                    }

                    var accepted = zoo.TryAddAnimal(animal);
                    Console.WriteLine(accepted ? "Животное принято!" : "Отказано ветеринарной клиникой.");
                    Console.WriteLine();
                }
