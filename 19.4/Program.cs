namespace _19._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> Nomi = new List<string>() { "Giuseppe" , "Mario", "Luigi" , "Samuele" , "Antonio" , "Maria" };
            Console.WriteLine("inserisci una posizione");
            int pos;
            while(!int.TryParse(Console.ReadLine(), out pos))
            {
                Console.WriteLine("posizione non valida, reinserisci");
            }
            if (pos < 1 || pos > Nomi.Count)
            {
                Console.WriteLine("posizione non valida");
                return;
            }
            Console.WriteLine("{0}", Nomi[pos-1]);

        }
    }
}
