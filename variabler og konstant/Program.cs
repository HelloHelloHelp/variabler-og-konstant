using variabler_og_konstant;

Console.WriteLine("Skriv din fødselsdato(som 10.1.2001): ");  
DateOnly dateOnly = DateOnly.Parse(Console.ReadLine());
var R = new {
    Alder = DateTime.Now.Year - dateOnly.Year,
    Pensionsalder = 70,
    ÅrKrav = 70 - (DateTime.Now.Year - dateOnly.Year)
};
Console.WriteLine("du er " + R.Alder + " år gammel.");
Console.WriteLine("Pensionsalderen er: " + R.Pensionsalder);
if(R.ÅrKrav < 5)
{
    Console.WriteLine("Du har " + R.ÅrKrav + " år til pension.");
    Console.WriteLine("Du skal tjekke din pension opsparing");
}
else if(R.ÅrKrav >= R.Pensionsalder)
{
    Console.WriteLine("Du er " + R.Alder + " år gammel, og du kan gå på pension.");
}
else 
{
    Console.WriteLine("Du har " + R.ÅrKrav + " år til pension.");
}

/*DTO result = DTO.Result(dateOnly);
Console.WriteLine("Du er " + result.Alder + " år gammel.");
Console.WriteLine("Pensionsalderen er: " + result.Pensionsalder);
if (result.ÅrKrav < 5)
{
    Console.WriteLine("Du har " + result.ÅrKrav + " år til pension.");
    Console.WriteLine("Du skal tjekke din pension opsparing");

}
else if(result.ÅrKrav >= result.Pensionsalder)
{
    Console.WriteLine("Du er " + result.Alder + " år gammel, og du kan gå på pension.");
}
else 
{
    Console.WriteLine("Du har " + result.ÅrKrav + " år til pension.");
}*/
