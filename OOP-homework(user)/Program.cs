using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Practice;

class Program
{


    static void Main()
    {
        User[] users = new User[3];
        int userCount = 0;

        for (int i = 0; i < users.Length; i++)
        {
            Console.Write($"\n New user number {i + 1}.");

            Console.Write("Enter name:");
            string fullname = Console.ReadLine();

            Console.Write("Enter Email:");
            string email = Console.ReadLine();

            Console.Write("Enter age:");
            int.TryParse(Console.ReadLine(), out int age);

            Console.Write("Enter password:");
            string password = Console.ReadLine();

            users[i] = new User(fullname, email, password, age);

            userCount++;
        }


        while (true)
        {
            Console.WriteLine("\n MENU ");
            Console.WriteLine("1. Show all users");
            Console.WriteLine("2. Get info about ID");
            Console.WriteLine("0. Exit ");
            Console.Write("Enter choose: ");
            string choice = Console.ReadLine();


            switch (choice) 
            {

                case "1":
                    Console.WriteLine("\n All users:");
                    for (int i = 0; i < userCount; i++)
                    {
                        Console.WriteLine(users[i].GetInfo());
                    }
                    break;


                case "2":
                    Console.WriteLine("Enter ID of user: ");
                    if (int.TryParse(Console.ReadLine(), out int ID))
                    {
                        bool found = false;
                        for (int i = 0; i < userCount; i++)
                        {
                            if (users[i].Id == ID)
                            {
                                found = true;
                                break;
                            }

                            if (!found)
                                Console.WriteLine("Id of user isnt found");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Wrong Id");
                    }
                    break;

                case "0":
                    Console.WriteLine("Programm is finished");
                    return;

                default:
                    Console.WriteLine("Wrong choice");
                    break;
            }

        }


    }
}