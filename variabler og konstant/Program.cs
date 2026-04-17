using variabler_og_konstant;

Console.WriteLine("Skriv din fødselsdato (som 10.1.2001):");
var input = Console.ReadLine();
if (!DateOnly.TryParse(input, out var dateOnly))
{
    Console.WriteLine("Ugyldig dato. Brug formatet dag.måned.år (fx 10.1.2001).");
    return;
}

DTO result = DTO.Result(dateOnly);
Console.WriteLine(result.Besked1);
Console.WriteLine(result.Besked2);
Console.WriteLine(result.Besked3);
Console.WriteLine(result.Besked4);

/*A a = A.Beregn(dateOnly);

Console.WriteLine(a.Besked1);
Console.WriteLine(a.Besked2);
Console.WriteLine(a.Besked3);
Console.WriteLine(a.Besked4);*/


