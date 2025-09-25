class Person
{
    public string Name { get; }
    public string Address { get; set; }

    public Person(string name, string address)
    {
        Name = name;
        Address = address;
    }

    public override string ToString()
    {
        return $"Person [name: {Name},address: {Address}]";
    }
}