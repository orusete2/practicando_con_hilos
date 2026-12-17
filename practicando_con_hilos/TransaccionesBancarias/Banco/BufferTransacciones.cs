using System.Threading;

class BufferTransacciones
{
    private readonly Transaccion[] datos = new Transaccion[10];
    private int sigEnt, sigSal, ocupados;
    private readonly object cerrojo = new object();

    public void Almacenar(Transaccion t)
    {
        lock (cerrojo)
        {
            while (ocupados == datos.Length)
                Monitor.Wait(cerrojo);

            datos[sigEnt] = t;
            sigEnt = (sigEnt + 1) % datos.Length;
            ocupados++;

            Monitor.PulseAll(cerrojo);
        }
    }

    public Transaccion Extraer()
    {
        lock (cerrojo)
        {
            while (ocupados == 0)
                Monitor.Wait(cerrojo);

            Transaccion t = datos[sigSal];
            sigSal = (sigSal + 1) % datos.Length;
            ocupados--;

            Monitor.PulseAll(cerrojo);

            return t;
        }
    }
}