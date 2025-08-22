// Program.cs
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
      
        Circulo circulo = new Circulo(3.5);    // Radio = 3.5
        Rectangulo rectangulo = new Rectangulo(4, 7); // Ancho=4, Alto=7

        List<Forma> formas = new List<Forma>();

    
        formas.Add(circulo);
        formas.Add(rectangulo);

        foreach (Forma forma in formas)
        {
            Console.WriteLine($"La forma {forma.Nombre} tiene un área de: {forma.CalcularArea():F2}");
        }

        Console.ReadLine();
    }
}
