class SantaList
{
    // Listan börjar med sex personer.
    private readonly List<Person> people = new()
    {
        new Person("Yvonnel", Status.Nice),
        new Person("Zaknafein", Status.Naughty),
        new Person("Jarlaxle", Status.Nice),
        new Person("Dinin", Status.Naughty),
        new Person("Quenthel", Status.Nice),
        new Person("Gromph", Status.Naughty)
    };

    // Hämtar alla personer.
    public List<Person> GetAll()
    {
        return people;
    }

    // Lägger till en person.
    public void Add(Person person)
    {
        people.Add(person);
    }
}
