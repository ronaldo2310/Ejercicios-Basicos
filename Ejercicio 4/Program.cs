namespace Ejercicio_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese un numero: ");
            int numero = int.Parse(Console.ReadLine());

            int i = 1;

            Console.WriteLine("\n La tabla de multiplicar del " + numero + " es: ");
            do
            {
                Console.WriteLine(numero + " x " + i + " = " + (numero * i));
                i++;
            } while (i <= 10);
        }
    }
}
