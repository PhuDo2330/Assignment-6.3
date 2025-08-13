using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6._3
{
    public class Customer // holding customer info
    {
        public string FirstName { get; set; } // stroe firstname 

        public string LastName { get; set; } // store lastname 
        public int Number { get; set; } // store ticket number
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // create an object to store queue order 

            Queue<Customer> queue = new Queue<Customer>();

            // Use built in function random to generate random number 

            Random random = new Random();



            Console.WriteLine(" Welcome to the Coffee House! ");



            while (true)
            {
                Console.WriteLine("\nPlease choose from the following: ");

                Console.Write("\n 1: Get on the Queue ");
                Console.Write("\n 2: Call the next person");

                Console.Write("\n 3: exist ");

                Console.Write("\n Please enter your choice here: ");


                string input = Console.ReadLine().ToLower();



                if (input == "3")
                {
                    break;

                }

                else if (input == "1")
                {

                    Console.Write(" Please enter your First Name: ");
                    string firstname = Console.ReadLine().ToLower();

                    Console.Write("Please enter your Last Name: ");
                    string lastname = Console.ReadLine().ToLower();

                    // Create customer object to store the customer info

                    Customer newcustomer = new Customer
                    {
                        FirstName = firstname,
                        LastName = lastname,
                        Number = random.Next(1, 100)


                    };

                    // now I need to add customer to the queue 

                    queue.Enqueue(newcustomer);

                    // Print the result 

                    Console.WriteLine($"Hello {firstname}, Your ticket number is: {newcustomer.Number}");


                    // Display the current queue 
                    Console.WriteLine("\n Current Queue: ");
                    foreach (var customer in queue)
                    {
                        Console.WriteLine($"{customer.Number}: {customer.FirstName}, {customer.LastName}");
                    }

                }

                else if (input == "2")
                {
                    if (queue.Count == 0)
                    {

                        Console.WriteLine(" You either broke or have a good day, no more headache");
                    }
                    else if (queue.Count > 0)
                    {
                        // deque it 

                        Customer served = queue.Dequeue();

                        Console.WriteLine($"Now Serving: {served.FirstName} {served.LastName} {served.Number})");


                    }
                }


            }
        }
    }
}
