using System;
using System.Threading;

class Cuenta
{
    private int saldo;
    private readonly object bloqueo = new object();

    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo
    {
        get
        {
            lock (bloqueo)
            {
                return saldo;
            }
        }
    }

    public void Ingresar(int cantidad)
    {
        lock (bloqueo)
        {
            saldo += cantidad;
            Console.WriteLine("Ingreso: " + cantidad);
            Monitor.PulseAll(bloqueo);
        }
    }

    public void Retirar(int cantidad)
    {
        lock (bloqueo)
        {
            while (saldo < cantidad)
            {
                Console.WriteLine("Esperando saldo suficiente");
                Monitor.Wait(bloqueo);
            }

            saldo -= cantidad;
            Console.WriteLine("Retirada: " + cantidad);
        }
    }
}

class Ej6
{
    static void Main()
    {
        Cuenta c = new Cuenta(0);

        Thread ret = new Thread(() => c.Retirar(50));

        Thread ing = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                c.Ingresar(10);
                Thread.Sleep(100);
            }
        });

        ret.Start();
        ing.Start();

        ret.Join();
        ing.Join();

        Console.WriteLine("Saldo final: " + c.Saldo);
    }
}
