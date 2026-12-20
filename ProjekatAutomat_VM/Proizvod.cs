using System;
using System.Collections.Generic;

namespace ProjekatAutomat_VM
{
    public class Proizvod
    {
        public string Id { get; set; }
        public int Cena { get; set; }
        public int Kolicina { get; set; }
        public Proizvod(string id, int cena, int kolicina)
        {
            Id = id;
            Cena = cena;
            Kolicina = kolicina;
        }
        public override string ToString()
        {
            return $"ID {Id} | {Kolicina}/5\r\n{Cena} din";
        }
    }
}
