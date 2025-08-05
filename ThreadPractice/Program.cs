using System;
using System.Threading;

class Program
{
    static void PrintNumbersA()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Thread A: {i}");
            Thread.Sleep(500); // wait 0.5 seconds to Simulate work
        }
    }

    static void PrintNumbersB()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Thread B: {i}");
            Thread.Sleep(300); // wait 0.3 seconds to Simulate work
        }

    }


    static void Main(string[] args)
    {
        Thread t1 = new Thread(PrintNumbersA);
        Thread t2 = new Thread(PrintNumbersB);


        t1.Start();
        t2.Start();

        //optional: wait for both threads to finish
        t1.Join();
        t2.Join();
        
        Console.WriteLine("Both threads have completed execution.");
    }
}