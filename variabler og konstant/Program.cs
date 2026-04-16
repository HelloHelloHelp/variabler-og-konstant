using variabler_og_konstant;

Console.WriteLine("Skriv din fødselsdato(som 10.1.2001): ");  
DateOnly dateOnly = DateOnly.Parse(Console.ReadLine());
//Console.WriteLine("Du er født den: " + dateOnly);
DTO result = DTO.Result(dateOnly);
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
}
