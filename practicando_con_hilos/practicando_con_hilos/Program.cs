using System;
using System.Threading;

class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin;

    public long Resultado { get; private set; }

    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    public void Run()
    {
        for (int i = ini; i < fin; i++)
        {
            Resultado += datos[i];
        }
    }
}

class Program
{
    static void Main()
    {
        int[] datos = new int[1000];

        for (int i = 0; i < 1000; i++)
        {
            datos[i] = i + 1;
        }

        Sumador[] sumadores = new Sumador[4];
        Thread[] hilos = new Thread[4];

        for (int i = 0; i < 4; i++)
        {
            sumadores[i] = new Sumador(datos, i * 125, (i + 1) * 125);
            hilos[i] = new Thread(sumadores[i].Run);
            hilos[i].Start();
        }

        long total = 0;

        for (int i = 0; i < 4; i++)
        {
            hilos[i].Join();
            total += sumadores[i].Resultado;
        }

        Console.WriteLine("Total: " + total);
    }
}