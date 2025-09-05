namespace ejercicio10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Pide al usuario un número de días e indica cuántas semanas completas y cuántos días sobran. Usa operaciones básicas y estructuras if.
            Console.Write("Ingrese un numero de dias: ");
            int dias = int.Parse(Console.ReadLine());
            int semanas = dias / 7;
            int diasSobrantes = dias % 7;
            Console.WriteLine(dias + " dias son " + semanas + " semanas completas y " + diasSobrantes + " dias sobrantes.");
        }
    }
}
