using System;

// Abstraction
class Laptop
{
    private string _brand;
    public string Brand // getter and setter for variable
    {
        set { _brand = value; }
        get { return _brand; }
    }

    private string _model;
    public string Model // getter and setter for variable
    {
        set { _model = value; }
        get { return _model; }
    }

    public void laptopDetails() // method for printing the details of laptop , motherBoardInfo() is private so need to invoke in class only ,so called here.
    {
        Console.WriteLine("Brand : " + _brand);
        Console.WriteLine("Model : " + _model);
        motherBoardInfo();
    }

    private void motherBoardInfo() // private method for printing info of mother board
    {
        Console.WriteLine("Mother Board Information");
    }
}

// Inheritance
class Sponsor
{
    protected string owner = "Rakuteen "; 
}

class Team : Sponsor
{
    private string teamName;

    public Team(string tm) // constructor for assigning the taemname
    {
        teamName = tm;
    }

    public string printInfo() // method for priting the name of sponser and teamname
    {
        return owner + "Sponsor of " + teamName;
    }
}

// Polymorphism
class Bird
{
    public virtual void voice()  
    {
        Console.WriteLine("Turr Turr");
    }
}

class Duck : Bird
{
    public override void voice()
    {
        Console.WriteLine("Quack Quack");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("----- Abstraction -----");
        Laptop l1 = new Laptop();
        l1.Brand = "Asus";
        l1.Model = "Vivobook";
        l1.laptopDetails();

        Console.WriteLine("\n----- Polymorphism -----");
        Bird bird = new Bird();
        Duck duck = new Duck();
        bird.voice();
        duck.voice();

        Console.WriteLine("\n----- Inheritance -----");
        Team titans = new Team("Titans");
        Console.WriteLine(titans.printInfo());

        Console.ReadKey();
    }
}
