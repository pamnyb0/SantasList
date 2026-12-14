class Person
{
    public string Name { get; set; }
    public Status Status { get; set; }

    public Person(string name, Status status)
    {
        Name = name;
        Status = status;
    }
}
