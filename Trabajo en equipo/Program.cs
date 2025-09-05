namespace Trabajo_en_equipo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese un numero: ");
            int numero = int.Parse(Console.ReadLine());
            
            int suma = 0;
            int i = 1;
            while (i <= numero)
            {
                suma += i;
                i++;
            }

            Console.WriteLine("La suma es: " + suma);
        }
    }
}
