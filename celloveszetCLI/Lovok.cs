using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace celloveszetCLI
{
    
    public class Lovok
    {
        
        public string nev { get; set; }
        public int elsoloves { get; set; }
        public int masodikloves { get; set; }
        public int harmadikloves { get; set; }
        public int negyedikloves { get; set; }

        public Lovok(string nev, int elsoloves, int masodikloves, int harmadikloves, int negyedikloves)
        {
            this.nev = nev;
            this.elsoloves = elsoloves;
            this.masodikloves = masodikloves;
            this.harmadikloves = harmadikloves;
            this.negyedikloves = negyedikloves;
        }

        public Lovok()
        {
        }

        public Lovok(string sor)
        {

            string[] temp = sor.Split(' ');

            nev = temp[0];
            elsoloves = int.Parse(temp[1]);
            masodikloves = int.Parse(temp[2]);
            harmadikloves = int.Parse(temp[3]);
            negyedikloves = int.Parse(temp[4]);


        }
    }
}
