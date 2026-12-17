using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Banco banco = new Banco();
        BufferTransacciones buffer = new BufferTransacciones();

        Lector lector = new Lector(buffer);
        Thread hiloLector = new Thread(lector.Run);

        Thread[] trabajadores = new Thread[3];

        for (int i = 0; i < 3; i++)
        {
            Trabajador trabajador = new Trabajador(banco, buffer);
            trabajadores[i] = new Thread(trabajador.Run);
        }

        hiloLector.Start();

        foreach (Thread t in trabajadores)
            t.Start();

        hiloLector.Join();

        foreach (Thread t in trabajadores)
            t.Join();

        int total = 0;

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Cuenta " + i + ": " + banco.Cuentas[i].Saldo + " euros");
            total += banco.Cuentas[i].Saldo;
        }

        Console.WriteLine("Saldo total: " + total);
        Console.WriteLine("Aplicadas: " + banco.Aplicadas);
        Console.WriteLine("Rechazadas: " + banco.Rechazadas);
        Console.WriteLine("Transferencias totales: " +
            (banco.Aplicadas + banco.Rechazadas));
    }
}