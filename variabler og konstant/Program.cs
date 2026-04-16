using variabler_og_konstant;

Console.WriteLine("Skriv din fødselsdato(som 10.1.2001): ");  
DateOnly dateOnly = DateOnly.Parse(Console.ReadLine());

/*DTO result = DTO.Result(dateOnly);
Console.WriteLine("Du er " + result.Alder + " år gammel.");
Console.WriteLine("Pensionsalderen er: " + result.Pensionsalder);

if (result.ÅrKrav < 5 && result.ÅrKrav != result.Pensionsalder)
{
    Console.WriteLine("Du har " + result.ÅrKrav + " år til pension.");
    Console.WriteLine("Du skal tjekke din pension opsparing");

}
else if(result.ÅrKrav >= result.Pensionsalder)
{
    Console.WriteLine("Du er " + result.Alder + " år gammel, og du kan gå på pension.");
}
else if (result.ÅrKrav < 0)
{
    Console.WriteLine("Du er allerede over alderen og kan gå på pension.");
}
else 
{
    Console.WriteLine("Du har " + result.ÅrKrav + " år til pension.");
}*/

A a = A.Beregn(dateOnly);

Console.WriteLine("Du er " + a.Alder + " år gammel.");
Console.WriteLine("Pensionsalderen er: " + a.Pensionsalder);
if (a.ÅrKrav < 5 && a.ÅrKrav >= 0)
{
    Console.WriteLine("Du har " + a.ÅrKrav + " år til pension.");
    Console.WriteLine("Du skal tjekke din pensionsopsparing.");
}
else if (a.ÅrKrav == 0)
{
    Console.WriteLine("Du er " + a.Alder + " år gammel, og du kan gå på pension.");
}
else if (a.ÅrKrav < 0)
{
    Console.WriteLine("Du er allerede over alderen og kan gå på pension.");
}
else
{
    Console.WriteLine("Du har " + a.ÅrKrav + " år til pension.");
}
    