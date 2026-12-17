class Trabajador
{
    private Banco banco;
    private BufferTransacciones buffer;

    public Trabajador(Banco banco, BufferTransacciones buffer)
    {
        this.banco = banco;
        this.buffer = buffer;
    }

    public void Run()
    {
        while (true)
        {
            Transaccion t = buffer.Extraer();

            if (t.Origen == -1)
                break;

            banco.Transferir(t);
        }
    }
}