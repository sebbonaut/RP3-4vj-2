using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sucelja
{
    internal class Natjecatelj : IUsporedivo, IInfo
    {
        string ime, prezime, sifra;
        int[] bodovi;
        public Natjecatelj(string ime, string prezime, 
            string sifra, int[] bodovi)
        {
            this.ime = ime;
            this.prezime = prezime;
            this.sifra = sifra;
            this.bodovi = bodovi;
        }
        decimal Ukupno
        {
            get
            {
                int suma = 0;
                foreach (int i in bodovi)
                {
                    suma += i;
                }
                return suma;
            }
        }
        decimal Prosjek
        {
            get
            {
                if(bodovi.Length > 0)
                    return Ukupno / bodovi.Length;
                return 0;
            }
        }
        public bool Usporedi(object objekt)
        {
            if (objekt is Natjecatelj a)
                return Prosjek <= a.Prosjek;
            return false;
        }
        public string Id => sifra;
        public void KratkiInfo()
            => Console.WriteLine($"{sifra} {Prosjek}");
        public void Info()
            => Console.WriteLine($"{sifra} {ime} {prezime}\n"
                + $"\tukupno: {Ukupno} bodova\n"
                + $"\tprosjek: {Prosjek:0.00} bodova po zadatku");
    }
}
