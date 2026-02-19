using System;
using System.ComponentModel.Design;

class PrimeNumberChecker
{
    public static void Main(string[] args)
    {
        //alrogitm 5.1.8
        //test if a given number is prime or composite
        //checks all numbers 2 <= d <= Sqrt(n)
        //if the number is prime, return 0
        //if the number is composite, return all divisors

        
        Console.WriteLine("[Prime Number Checker]");

        //while loop to continue until user inputs 0
        bool cont = true;
        while (cont)
        {
            //ask user for a number to check
            Console.Write("Enter a number: ");

            //store the given number as an int
            int num = Math.Abs(Int32.Parse(Console.ReadLine()));

            //if statement to check if the numer is a 0
            if (num == 0)
            {
                cont = false;
                Console.WriteLine("Shutting down...");
            }

            
            //else statement if num is not 0
            else
            {
                //if statement if num is 1
                if (num == 1)
                {
                    Console.WriteLine("1 is neither a prime nor a composite number");
                }

                //else statement if num is not 1
                else
                {

                    //find the floor function value of the square root of the number
                    int maxDivisor = (int)(Math.Sqrt(num));
                    //Console.WriteLine(maxDivisor);

                    //create an empty string which will store all divisors
                    string divisors = "";

                    //for loop to find any divisors starting from 2
                    for (int i = 2; i <= maxDivisor; i++)
                    {
                        //if i divides num, store it in divisors
                        if (num % i == 0)
                        {
                            divisors += i + ", ";
                        }
                    }

                    //check if divisors is empty, and if so, print 0 and state that num is prime
                    if (divisors.Equals(""))
                    {
                        Console.WriteLine("0");
                        Console.WriteLine(num + " is a prime number");
                    }

                    //print divisors and state that num is a composite number
                    else
                    {
                        //remove the last comma from divisors to make it look nicer
                        divisors = divisors.Substring(0, divisors.Length - 2);
                        Console.WriteLine("divisors: " + divisors);
                        Console.WriteLine(num + " is a composite number");
                    }
                }
                //line space for formatting
                Console.WriteLine();
            }
        }
    }
}
