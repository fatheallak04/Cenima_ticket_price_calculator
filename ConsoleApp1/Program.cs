using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("=====================================================");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("                   THE CINEMA TIME           ");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("=====================================================");
            Console.WriteLine("");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("This is our type , times, ticket price for our movies.....so Book your movie now : ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("--------------------------------------------------------------------------------------");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Type =>    Action            Comedy             Drama");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Price =>     10$               8$                 7$ ");
            Console.WriteLine("Times => Weekday / Weekend(add to price 2$)");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("-----------------------------------------------------------------------------------------");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("our offers for you:");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("-----------------------------");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("1- If the age is under 10, give a 50% discount.");
            Console.WriteLine("2- If you have a membership card, give a 20% discount.");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("------------------------------------------------------------------------------------------");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("please enter your information to calculate your movie ticket:");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("*********The final ticket price cannot be less than $3.");
            Console.WriteLine("");


            int movie_type = 0;
            int user_age = 0;
            char movie_day = '\0';
            string membership = "";

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("1-Action               2-Comedy                3-Drama");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("enter number of movie : ");
            movie_type = int.Parse(Console.ReadLine());
            if (movie_type > 0 && movie_type < 4)
            {
                Console.Write("enter your age : ");
                user_age = int.Parse(Console.ReadLine());
                if (user_age > 0 && user_age < 90)
                {
                    Console.Write("enter the day : (press d if weekday , and e if weekend) ");
                    movie_day = char.Parse(Console.ReadLine());
                    if (movie_day == 'd' || movie_day == 'e')
                    {
                        Console.Write("have a membership : (yes or no) ");
                        membership = Console.ReadLine();
                        if (membership == "yes" || membership == "no")
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine("*************************************************************");
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("The Entered Data :");
                            Console.WriteLine($"Movie type         => {movie_type}");
                            Console.WriteLine($"Age                => {user_age}");
                            Console.WriteLine($"Movie day          => {movie_day}");
                            Console.WriteLine($"Have a membership  => {membership}");
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine("*************************************************************");
                        }
                        else
                        {
                            Console.WriteLine("Invalid Data");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid Data");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Data");
                }
            }
            else
            {
                Console.WriteLine("Invalid Data");
            }


            double ticket_price = 0;
            switch (movie_type)
            {
                case 1:
                    ticket_price = 10;
                    if (movie_day == 'e')
                    {
                        ticket_price += 2;
                    }
                    if (user_age < 10)
                    {
                        ticket_price /= 2;
                    }
                    if(membership == "yes")
                    {
                        ticket_price -= 0.2;
                    }break;

                case 2:
                    ticket_price = 8;
                    if (movie_day == 'e')
                    {
                        ticket_price += 2;
                    }
                    if (user_age < 10)
                    {
                        ticket_price /= 2;
                    }
                    if (membership == "yes")
                    {
                        ticket_price -= 0.2;
                    }break;

                case 3:
                    ticket_price = 7;
                    if (movie_day == 'e')
                    {
                        ticket_price += 2;
                    }
                    if (user_age < 10)
                    {
                        ticket_price /= 2;
                    }
                    if (membership == "yes")
                    {
                        ticket_price -= 0.2;
                    }
                    break;
            }
            
            if(ticket_price < 3)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("sorry...The final ticket price cannot be less than $3.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($"The final ticket price : {ticket_price}$");
            }
           
        }
    }
}
