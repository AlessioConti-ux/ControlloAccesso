namespace ControlloAccesso
{
    internal class Program
    {

         static bool VerificaNome(string n, int c) {

            if (n == "Marco" || n == "Sara" || n == "Alessio" && c == 1234) {

                return true;

            }
            else
            {
                return false;
            }
        
         }

        static void Main(string[] args)
        {
            string n;
            int c = 0;

            Console.WriteLine("Inserisci il tuo nome");
            n = Console.ReadLine();

            Console.WriteLine("Inserisci il codice di accesso ( 4 cifre )");
            c = Convert.ToInt32(Console.ReadLine());

            if ( VerificaNome(n, c) == true ) {
                Console.WriteLine("Sei autorizzato ad entrare");
            }
            else
            {
                Console.WriteLine("Non sei autorizzato ad entrare");
            }
        }
    }
}
