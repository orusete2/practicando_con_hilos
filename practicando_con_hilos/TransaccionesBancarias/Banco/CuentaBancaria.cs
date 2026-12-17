class CuentaBancaria
{
    public int Saldo { get; private set; }

    public CuentaBancaria(int inicial)
    {
        Saldo = inicial;
    }

    public void Ingreso(int cant)
    {
        Saldo += cant;
    }

    public void Reintegro(int cant)
    {
        Saldo -= cant;
    }
}