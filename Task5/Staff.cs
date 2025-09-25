class Staff : Person
{
    public string School { get; set; }
    public double Pay { get; set; }
    public Staff(string name, string address, string school, double pay) : base(name, address)
    {
        School = school;
        Pay = pay;
    }

    public override string ToString()
    {
        return "Staff:" + base.ToString() + $". School: {School},Pay: {Pay}";
    }
}