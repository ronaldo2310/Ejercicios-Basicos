namespace ejercicio_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // pedir al usuario un numero e indicar si es positivo o negativo ocupando una estructura if
            Console.Write("Ingrese un numero: ");
            int numero = int.Parse(Console.ReadLine());
            if (numero >= 0)
            {
                Console.WriteLine("El numero es positivo");
            }
            else
            {
                Console.WriteLine("El numero es negativo");
            }
        }
    }
}
