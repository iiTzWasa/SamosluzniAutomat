using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProjekatAutomat_VM
{
    public class Automat
    {
        public List<Proizvod> Proizvodi { get; set; }
        public Automat()
        {
            Proizvodi = new List<Proizvod>();
        }
        public int NadjiProizvod(string id)
        {
            for (int i = 0; i < Proizvodi.Count; i++)
            {
                if (Proizvodi[i].Id == id)
                {
                    return i;
                }
            }
            return -1;
        }
        
    }
}
