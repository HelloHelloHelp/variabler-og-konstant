using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace variabler_og_konstant
{

    public class DTO
    {
        private const int five = 5;
        public string Besked1 { get; set; }
        public string Besked2 { get; set; }
        public string Besked3 { get; set; }
        public string Besked4 { get; set; }

        public static DTO Result(DateOnly dateOnly)
        {
            var ar = new AR(dateOnly);
            var alder = ar.Alder;
            var par = PAR.LoadFromFile();
            var pensionsalder = par.PensionsAlder;
            var årKrav = pensionsalder - alder;


            if (årKrav < five)
            {
                return new DTO
                {

                    Besked1 = $"Du er {alder} år gammel.",
                    Besked2 = $"Pensionsalderen er {pensionsalder}.",
                    Besked3 = $"Du har {årKrav} år til pension.",
                    Besked4 = "Du skal tjekke din pensionsopsparing.",
                };
            }
            else
            {
               
                return new DTO { 
                    Besked1 = $"Du er {alder} år gammel.",
                    Besked2 = $"Pensionsalderen er {pensionsalder}.",
                    Besked3 = $"Du har {årKrav} år til pension.",
                   
                };
            }
        }
    }

}


