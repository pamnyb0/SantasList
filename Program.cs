// Skapar tomtens lista.
SantaList santaList = new SantaList();

// Visar menyn tills man väljer att avsluta.
while (true)
{
    if (!Console.IsOutputRedirected) Console.Clear();
    Console.WriteLine("Tomtens lista");
    Console.WriteLine("1. Visa alla namn");
    Console.WriteLine("2. Lägg till ett namn");
    Console.WriteLine("3. Avsluta");
    Console.Write("Välj: ");

    string? choice = Console.ReadLine();

    // Avslutar programmet om man väljer 3.
    if (choice == "3")
    {
        break;
    }

    if (!Console.IsOutputRedirected) Console.Clear();

    if (choice == "1")
    {
        // Visar alla namn och deras status.
        foreach (Person person in santaList.GetAll())
        {
            Console.WriteLine($"{person.Name}: {person.Status}");
        }
    }
    else if (choice == "2")
    {
        Console.Write("Namn: ");
        string name = (Console.ReadLine() ?? "").Trim();

        // Kontrollerar att namnet inte är tomt.
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Namnet får inte vara tomt.");
        }
        else
        {
            Console.Write("Status (Naughty/Nice): ");
            string statusText = (Console.ReadLine() ?? "").Trim();

            // Kontrollerar att status är Naughty eller Nice.
            if (Enum.TryParse<Status>(statusText, true, out Status status)
                && Enum.IsDefined(status))
            {
                santaList.Add(new Person(name, status));
                Console.WriteLine("Personen har lagts till!");
            }
            else
            {
                Console.WriteLine("Skriv Naughty eller Nice.");
            }
        }
    }
    else
    {
        // Visar ett felmeddelande om valet är fel.
        Console.WriteLine("Ogiltigt val. Välj 1, 2 eller 3.");
    }

    // Väntar på Enter innan menyn visas igen.
    Console.WriteLine("\nTryck Enter för att fortsätta.");
    Console.ReadLine();
}
