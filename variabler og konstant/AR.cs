using System;

namespace variabler_og_konstant
{
    internal readonly struct AR
    {
        public DateOnly Fødselsdato { get; }
        public int Alder { get; }

        public AR(DateOnly dateOnly)
        {
            Fødselsdato = dateOnly;
            var today = DateOnly.FromDateTime(DateTime.Now);
            var age = today.Year - dateOnly.Year;
            if (today < dateOnly.AddYears(age)) age--;
            Alder = age;
        }

        public override string ToString() => Alder.ToString();
        public static int GetAlder(DateOnly dateOnly) => new AR(dateOnly).Alder;
    }
}