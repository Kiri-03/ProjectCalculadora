using System;
namespace calculadoraApp
{
    public class calculadoraApp
    {
        public int Sumar(int a, int b)
        {
            return a + b;
        }
        public int Restar(int a, int b)
        {
            return a - b;
        }
        public int Multiplicar(int a, int b)
        {
            return a * b;
        }
        public double Dividir(int a, int b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("No se puede dividir por cero.");
            }
            return (double)a / b;
        }

    }
    class Program
    {
        static void Main(string[] args)
        {
            var calc = new calculadoraApp();
            Console.WriteLine($"2 + 3 = {calc.Sumar(2, 3)}");

        }
    }
}
