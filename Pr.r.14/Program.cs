using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Pr.r._14
{
    internal class Program
    {
        struct zodiacSign
        {
            string lastName;
            string firstName;
            string zodiacsign;
            DateTime dateOfBirth;

            public zodiacSign (string lastName, string firstName, string zodiacsign, DateTime dateOfBirth)
            {
                this.lastName = lastName;
                this.firstName = firstName;
                this.zodiacsign = zodiacsign;
                this.dateOfBirth = dateOfBirth;
                String dayAndMonth = Convert.ToString(dateOfBirth = );
            }

            public void PrintInfo()
            {
                Console.WriteLine($"\nИнформация: {firstName} {lastName}"+
                    $"родился {dateOfBirth}"+
                    $"знак зодиака {zodiacsign}");
            }
            public void eventsForZodiacSign()
            {
                PrintInfo();
                Random rnd = new Random();
                string Aries = "21.03 - 19.04"; // овен
                string Taurus = "20.04 - 20.05"; //телецы
                string Twins = "21.05 - 20.06"; // близнецы
                string Cancer = "21.06 - 22.07"; //Рак
                string lion = "23.07 - 22.08"; //Лев
                string Maid = "23.08 - 22.09"; //Дева
                string Scales = "23.09 - 21.10"; // Весы
                string Scorpio = "22.10 - 21.11"; //Скорпион
                string Sagittarius = "22.11 - 21.12"; //Стрелец
                string Capricorn = "22.12 - 19.01"; //Козерог
                string Aquarius = "20.01 - 18.02"; //Водолей
                string Fish = "19.02 - 20.03"; //Рыбы
                
                string change = Convert.ToString(dateOfBirth) == ;


                switch (change)
                {
                    case Aries:
                        string[] characterOptions =
                            { ""}
                            int options = characterOptions[rnd.Next(characterOptions.Length)] ;
                           
                    case Taurus:
                        string[] characterOptions =
                            {

                            }
                    case Twins:
                        string[] characterOptions =
                            {

                            }
                    case Cancer:
                        string[] characterOptions =
                            {

                            }
                    case lion:
                        string[] characterOptions =
                            {

                            }
                    case Maid:
                        string[] characterOptions =
                            {

                            }
                    case Scales:
                        string[] characterOptions =
                            {

                            }
                    case Scorpio:
                        string[] characterOptions =
                            {

                            }
                    case Sagittarius:
                        string[] characterOptions =
                            {

                            }
                    case Capricorn:
                        string[] characterOptions =
                            {

                            }
                    case Aquarius:
                        string[] characterOptions =
                            {

                            }
                    case Fish:
                        string[] characterOptions =
                            {

                            }

                }
            }
        }
        static void Main(string[] args)
        {
            

    }
    }
}
