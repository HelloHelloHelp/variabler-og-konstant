using System.Text.Json;

namespace variabler_og_konstant
{
    public class A
    {
        private const int five = 5;
        public string Besked1 { get; set; }
        public string Besked2 { get; set; }
        public string Besked3 { get; set; }
        public string Besked4 { get; set; }
        public static A Beregn(DateOnly dateOnly)
        {

            var ar = new AR(dateOnly);
            var alder = ar.Alder;
            var par = PAR.LoadFromFile();
            var pensionsalder = par.PensionsAlder;


           var årKrav = pensionsalder - alder;

            if (årKrav < five)
            {
                return new A
                {

                    Besked3 = $"Du er {alder} år gammeln.",
                    Besked1 = $"Pensionsalderen er {pensionsalder}.",
                    Besked2 = $"Du har {årKrav} år til pension.",
                    Besked4 = "Du skal tjekke din pensionsopsparing.",

                };
            }
            else
            {
                return new A
                {

                    Besked3 = $"Du er {alder} år gammel.",
                    Besked1 = $"Pensionsalderen er {pensionsalder}.",
                    Besked2 = $"Du har {årKrav} år til pension.",
                };
            }
        }
    }
}