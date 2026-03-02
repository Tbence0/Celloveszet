
using System.Collections;
using System.Security.Cryptography.X509Certificates;

namespace celloveszetCLI
{
    public class Program
    {
        public static List<Lovok> cellovok = new List<Lovok>();
        public static void Main(string[] args)
        {
            Beolvas();
            Feladat8();
        }

        private static int Feladat8()
        {
            
            foreach (var item in cellovok)
            {
                int legnagy = cellovok.MaxBy(x => x.elsoloves)
            }
        }

        public static void Beolvas()
        {
            StreamReader sr = new StreamReader("lovesek.csv");

            while (!sr.EndOfStream)
            {
                cellovok.Add(new Lovok(sr.ReadLine()));
            }
            sr.Close();
        }

        
    }
}
