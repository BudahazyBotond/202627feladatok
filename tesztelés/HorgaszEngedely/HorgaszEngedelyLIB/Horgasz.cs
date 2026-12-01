using System;
using System.Collections.Generic;
using System.Text;

namespace HorgaszEngedelyLIB
{
    public class Horgasz
    {
        public string Nev { get; init; }
        public DateOnly Szul { get; init; }
        public string Lakcim { get; init; }
        public string Email { get; init; }
        public int Tel { get; init; }
        public int HorgaszId { get; init; }
        public string Tagsag { get; init; }
        public Engedelyek Engedely { get; init; }
        public Horgasz(string nev, DateOnly szul, string lakcim, string email, int tel, int horgaszId, string tagsag, Engedelyek engedely)
        {
            Nev = nev;
            Szul = szul;
            Lakcim = lakcim;
            Email = email;
            Tel = tel;
            HorgaszId = horgaszId;
            Tagsag = tagsag;
            Engedely = engedely;
        }
    }
}
