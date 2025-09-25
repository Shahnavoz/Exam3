class Student : Person
{
    public string Programm { get; set; }
    public int Year { get; set; }
    public double Fee { get; set; }
    public Student(string name, string address, string program, int year, double fee) : base(name, address)
    {
        Programm = program;
        Year = year;
        Fee = fee;
    }

    public override string ToString()
    {
        return "Student:"+base.ToString() + $". Programm: {Programm},Year: {Year},Fee: {Fee}";
    }
}