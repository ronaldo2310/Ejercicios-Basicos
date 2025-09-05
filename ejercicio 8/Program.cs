namespace ejercicio_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Pedir al usuario contraseña y repita la solicitud hasta que ingrese la correcta usuando bucle do while
            string contraseña = "admin";
            string ingreso;
            do
            {
                Console.Write("Ingrese la contraseña: ");
                ingreso = Console.ReadLine();
                if (ingreso != contraseña)
                {
                    Console.WriteLine("Contraseña incorrecta, intente de nuevo.");
                }
            } while (ingreso != contraseña);
            Console.WriteLine("Contraseña correcta, bienvenido.");

        }
    }
}
