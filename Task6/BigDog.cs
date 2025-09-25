class BigDog : Dog
{
    public BigDog(string name) : base(name)
    {
    }

    public override void Greets()
    {
        System.Console.WriteLine("Wooow"); ;
    }

    public void Greets(Dog dog)
    {
        System.Console.WriteLine("Wooooo");
    }

    public void Greets(BigDog bigDog)
    {
        System.Console.WriteLine("Woooooooooow");
    }

}