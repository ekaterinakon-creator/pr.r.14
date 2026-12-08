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
            string firstname, lastname, zodiacSign;
            uint day, month, year;

            public ZodiacSign(string firstname, string lastname, string zodiacSign, uint day, uint month, uint year)
            {
                this.firstname = firstname;
                this.lastname = lastname;
                this.zodiacSign = zodiacSign;
                this.day = day;
                this.month = month;
                this.year = year;
            }
            public void PrintInfoObjStruct()
            {
                Console.WriteLine($"Ваше имя: {firstname}");
                Console.WriteLine($"Ваша фамилия: {lastname}");
                Console.WriteLine($"Ваш знак зодиака: {zodiacSign}");
                Console.WriteLine($"Ваша дата рождения: {day}.{month}.{year}");
            }
            public bool CheckLastname(string searchLastname)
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
        static string ReadString(string text)
        {
            while (true)
            {
                try
                {
                    Console.Write(text);
                    string input = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(input))
                        throw new Exception("пустая строка");
                    return input.Trim();
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }
            }
        }
        static uint ReadUInt(string text)
        {
            while (true)
            {
                try
                {
                    Console.Write(text);
                    return Convert.ToUInt32(Console.ReadLine());
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }
            }
        }
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Title = "Практическая работа № 14";
                Console.ForegroundColor = ConsoleColor.White;
                Console.BackgroundColor = ConsoleColor.DarkYellow;
                Console.Clear();
                Console.WriteLine("Здравствуйте!");
                uint count = ReadUInt("Введите количество человек: ");
                ZodiacSign[] people = new ZodiacSign[count];
                for (uint i = 0; i < count; i++)
                {
                    string firstname = ReadString($" Введите имя {i + 1} человека: ");
                    string lastname;
                    while (true)
                    {
                        lastname = ReadString(" Введите фамилию: ");
                        bool duplicate = false;
                        for (uint j = 0; j < i; j++)
                        {
                            if (people[j].CheckLastname(lastname))
                            {
                                duplicate = true;
                                break;
                            }
                        }
                        if (duplicate)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Человек с такой фамилией уже существует! Введите другую фамилию.");
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        else
                        {
                            break;
                        }
                    }
                    string zodiacSign;
                    while (true)
                    {
                        zodiacSign = ReadString(" Введите знак зодиака: ").ToLower();

                        if (zodiacSign == "овен" || zodiacSign == "телец" || zodiacSign == "близнецы" ||
                            zodiacSign == "рак" || zodiacSign == "лев" || zodiacSign == "дева" ||
                            zodiacSign == "весы" || zodiacSign == "скорпион" || zodiacSign == "стрелец" ||
                            zodiacSign == "козерог" || zodiacSign == "водолей" || zodiacSign == "рыбы")
                            break;

                        HandleError(new Exception("такого знака зодиака нет. Попробуйте еще раз"));
                    }
                    uint day, month, year;
                    while (true)
                    {
                        day = ReadUInt(" Введите день рождения: ");
                        if (day >= 1 && day <= 31) break;
                        HandleError(new Exception("день должен быть от 1 до 31"));
                    }
                    while (true)
                    {
                        month = ReadUInt(" Введите месяц рождения: ");
                        if (month >= 1 && month <= 12) break;
                        HandleError(new Exception("месяц должен быть от 1 до 12"));
                    }
                    while (true)
                    {
                        year = ReadUInt(" Введите год рождения: ");
                        if (year >= 1 && year <= 2026) break;
                        HandleError(new Exception("год должен быть от 1 до 2026"));
                    }
                    people[i] = new ZodiacSign(firstname, lastname, zodiacSign, day, month, year);
                }
                string searchLastname = ReadString("\nВведите фамилию для поиска: ");
                bool found = false;
                for (uint i = 0; i < count; i++)
                {
                    if (people[i].CheckLastname(searchLastname))
                    {
                        found = true;
                        people[i].EventsForZodiacSign();
                    }
                }
                if (!found)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Человек с такой фамилией не найден :(");
                    Console.ForegroundColor = ConsoleColor.White;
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
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Такого варианта ответа нет. попробуйте еще раз.");
                                Console.ForegroundColor = ConsoleColor.White;
                                break;
                            }
                    }
                }
            }
        }
    }
}