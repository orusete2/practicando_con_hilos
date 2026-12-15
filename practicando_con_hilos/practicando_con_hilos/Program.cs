using System;
using System.Threading;

class Program
{
    static void MostrarNumeros(int inicio)
    {
        for (int i = inicio; i <= 1000; i += 2)
        {
            Console.WriteLine(Thread.CurrentThread.Name + ": " + i);
        }
    }

    static void Main()
    {
        Thread pares = new Thread(() => MostrarNumeros(0));
        Thread impares = new Thread(() => MostrarNumeros(1));

        pares.Name = "pares";
        impares.Name = "impares";

        pares.Start();
        impares.Start();

        pares.Join();
        impares.Join();

        Console.WriteLine("Fin");
    }
}