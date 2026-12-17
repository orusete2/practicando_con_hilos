using System;

class Lector
{
    private BufferTransacciones buffer;

    public Lector(BufferTransacciones buffer)
    {
        this.buffer = buffer;
    }

    public void Run()
    {
        Random random = new Random();

        for (int i = 0; i < 200; i++)
        {
            int origen = random.Next(0, 5);
            int destino = random.Next(0, 5);

            while (origen == destino)
            {
                destino = random.Next(0, 5);
            }

            int cantidad = random.Next(1, 601);

            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
        }

        for (int i = 0; i < 3; i++)
        {
            buffer.Almacenar(new Transaccion(-1, -1, 0));
        }
    }
}