namespace variabler_og_konstant
{
    public class A
    {
        public int Alder { get; set; }
        public int Pensionsalder { get; set; }
        public int ÅrKrav { get; set; }

        public static A Beregn(DateOnly dateOnly)
        {
            int alder = DateTime.Now.Year - dateOnly.Year;
            int pensionsalder = 70;
            int årKrav = pensionsalder - alder;

            return new A
            {
                Alder = alder,
                Pensionsalder = pensionsalder,
                ÅrKrav = årKrav
            };
        }
    }
}