class Banco
{
    public CuentaBancaria[] Cuentas = new CuentaBancaria[5];

    public int Aplicadas;
    public int Rechazadas;

    private readonly object cerrojo = new object();

    public Banco()
    {
        for (int i = 0; i < 5; i++)
        {
            Cuentas[i] = new CuentaBancaria(1000);
        }
    }

    public void Transferir(Transaccion t)
    {
        lock (cerrojo)
        {
            if (Cuentas[t.Origen].Saldo >= t.Cantidad)
            {
                Cuentas[t.Origen].Reintegro(t.Cantidad);
                Cuentas[t.Destino].Ingreso(t.Cantidad);
                Aplicadas++;
            }
            else
            {
                Rechazadas++;
            }
        }
    }
}