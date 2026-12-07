//***********************************************************************
//* Практическая работа № 14                                            *
//* Выполнила: Кондратюк Е.С., группа 2ИСП                              *
//* Задание: Высокоуровневые языки програмирования                      *
//***********************************************************************
using System;
namespace Pr.r._14
{
    internal class Program
    {
        struct ZodiacSign
        {
            string firstname, lastname, zodiacSign, dateOfBirth;

            public ZodiacSign(string firstname, string lastname, string zodiacSign, string dateOfBirth)
            {
                this.firstname = firstname;
                this.lastname = lastname;
                this.zodiacSign = zodiacSign;
                this.dateOfBirth = dateOfBirth;
            }
            public void PrintInfoObjStruct()
            {
                Console.WriteLine($"Ваше имя: {firstname}");
                Console.WriteLine($"Ваша фамилия: {lastname}");
                Console.WriteLine($"Ваш знак зодиака: {zodiacSign}");
                Console.WriteLine($"Ваша дата рождения: {dateOfBirth}");
            }

            public bool FindObjStruct(string searchLastname)
            {
                if (lastname.ToLower() == searchLastname.ToLower())
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            public void EventsForZodiacSign()
            {
                PrintInfoObjStruct();
                Random rnd = new Random();
                int choice = rnd.Next(1, 11);
                switch (choice)
                {
                    case 1:
                        {
                            Console.WriteLine("Твое предсказание на сегодня: Многое станет складываться хорошо, и даже в самых смелых начинаниях вы сможете рассчитывать на поддержку звезд");
                            break;
                        }
                    case 2:
                        {
                            Console.WriteLine("Твое предсказание на сегодня: В первой половине дня могут напомнить о себе люди, с которыми вы когда-то поддерживали очень близкие отношения, но потом расстались");
                            break;
                        }
                    case 3:
                        {
                            Console.WriteLine("Твое предсказание на сегодня: Вы будете понимать родственников с полуслова, а они охотно откликнутся на ваши предложения");
                            break;
                        }
                    case 4:
                        {
                            Console.WriteLine("Твое предсказание на сегодня: Начинать день стоит с завершения старых дел, которым вы уже отдали немало сил");
                            break;
                        }
                    case 5:
                        {
                            Console.WriteLine("Твое предсказание на сегодня: Если вам кто-то давно нравится, самое время показать свой интерес");
                            break;
                        }
                    case 6:
                        {
                            Console.WriteLine("Твое предсказание на сегодня: Вполне вероятно, что возникнет повод для большого торжества");
                            break;
                        }
                    case 7:
                        {
                            Console.WriteLine("Твое предсказание на сегодня: Не стоит никуда торопиться");
                            break;
                        }
                    case 8:
                        {
                            Console.WriteLine("Твое предсказание на сегодня: Потребуется осторожность во всем, что касается финансов");
                            break;
                        }
                    case 9:
                        {
                            Console.WriteLine("Твое предсказание на сегодня: Середина дня будет благоприятной для решения практических вопросов, а также для крупных покупок");
                            break;
                        }
                    case 10:
                        {
                            Console.WriteLine("Твое предсказание на сегодня: День будет довольно беспокойным");
                            break;
                        }
                }
            }
        }
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ошибка: " + ex.Message);
            Console.ForegroundColor = ConsoleColor.White;
        }
        static void Main(string[] args)
        {
            while (true)
            {
                try
                {
                    Console.Title = "Практическая работа № 14";
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    Console.Clear();
                    Console.WriteLine("Здравствуйте!");
                    Console.Write("Введите количество человек: ");
                    uint count = Convert.ToUInt32(Console.ReadLine());
                    ZodiacSign[] people = new ZodiacSign[count];
                    for (uint i = 0; i < count; i++)
                    {
                        Console.Write($" Введите имя {i + 1} человека: ");
                        string firstname = Console.ReadLine();
                        string lastname;
                        while (true)
                        {
                            Console.Write(" Введите фамилию: ");
                            lastname = Console.ReadLine();
                            bool duplicate = false;
                            for (uint j = 0; j < i; j++)
                            {
                                if (people[j].FindObjStruct(lastname))
                                {
                                    duplicate = true;
                                    break;
                                }
                            }
                            if (duplicate)
                            {
                                Console.WriteLine(" Человек с такой фамилией уже существует! Введите другую фамилию.");
                            }
                            else
                            {
                                break;
                            }
                        }
                        Console.Write(" Введите знак зодиака: ");
                        string zodiacSign = Console.ReadLine();
                        Console.Write(" Введите дату рождения: ");
                        string dateOfBirth = Console.ReadLine();
                        people[i] = new ZodiacSign(firstname, lastname, zodiacSign, dateOfBirth);
                    }
                    Console.Write("\nВведите фамилию для поиска: ");
                    string searchLastname = Console.ReadLine();
                    bool found = false;
                    for (uint i = 0; i < count; i++)
                    {
                        if (people[i].FindObjStruct(searchLastname))
                        {
                            found = true;
                            people[i].EventsForZodiacSign();
                        }
                    }
                    if (!found)
                    {
                        Console.WriteLine("Человек с такой фамилией не найден :(");
                    }
                }
                catch (FormatException fex)
                {
                    HandleError(fex);
                }
                catch (OverflowException oex)
                {
                    HandleError(oex);
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }
                bool exit = false;
                while (!exit)
                {
                    Console.Write("\nХотите выполнить программу еще раз? (да - 1, нет - 0): ");
                    string answer = Console.ReadLine();
                    switch (answer)
                    {
                        case "1":
                            {
                                exit = true;
                                break;
                            }
                        case "0":
                            {
                                exit = true;
                                return;
                            }
                        default:
                            {
                                Console.WriteLine("Такого варианта ответа нет. попробуйте еще раз.");
                                break;
                            }
                    }
                }
            }
        }
    }
}