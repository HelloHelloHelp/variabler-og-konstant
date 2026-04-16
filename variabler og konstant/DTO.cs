using System;
using System.Collections.Generic;
using System.Text;

namespace variabler_og_konstant
{
    public class DTO
    {
        public int Alder { get; set; }
        public int ÅrKrav { get; set; }
        public int Pensionsalder { get; set; } = 70;
        public int ÅrKvarPension { get; set; }
        public static DTO Result(DateOnly dateOnly)
        {
            int pensionalder = 70;
            int alder = DateTime.Now.Year - dateOnly.Year;
            int årKrav = pensionalder - alder;

           return new DTO { Alder = alder, ÅrKrav = årKrav };
        }
    }

}


