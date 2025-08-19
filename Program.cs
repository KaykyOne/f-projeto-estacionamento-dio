using System;
using System.Collections.Generic;

class Carro
{
    public string Placa { get; set; } = string.Empty;
    public string Dono { get; set; } = string.Empty;
    public int DiasEstadia { get; set; } = 0;

    public Carro(string placa, string dono, int diasEstadia)
    {
        this.Placa = placa;
        this.Dono = dono;
        this.DiasEstadia = diasEstadia;
    }
}

class Program
{
    static void Main()
    {
        List<Carro> carroList = new List<Carro>();
        carroList.Add(new Carro("ABC-1234", "Kayky", 2));

        foreach (var carro in carroList)
        {
            if (carro.Placa == "ABC-1234")
            {
                Console.WriteLine(carro.Dono);
                Console.WriteLine($"Você tem q pagar: {CalcularEstadia(carro.DiasEstadia)} dolares!");
                return;
            }
        }
    }

    private static int CalcularEstadia(int dias)
    {
        int total = dias * 2;
        return total;
    }
}


