using System;

public class Coche
{
    private int gasolina;

    public Coche(int gasolina)
    {
        this.gasolina = gasolina;
        Console.WriteLine("Tenemos " + gasolina + " litros");
    }

    public void Arrancar()
    {
        if (gasolina > 0)
        {
            Console.WriteLine("Arranca");
        }
        else
        {
            Console.WriteLine("No arranca");
        }
    }

    public void Conducir()
    {
        if (gasolina > 0)
        {
            gasolina--;
            Console.WriteLine("Quedan " + gasolina + " litros");
        }
        else
        {
            Console.WriteLine("No se mueve");
        }
    }
}