
public class Circulo : Forma
{
    public double Radio { get; set; }

    public Circulo(double radio) : base("Círculo")
    {
        Radio = radio;
    }

   
    public override double CalcularArea()
    {
        return System.Math.PI * System.Math.Pow(Radio, 2);
    }
}
