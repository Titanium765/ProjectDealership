class SuperCar : Car {

    private bool IsExhaustOpen { get; set; }
    public int TopSpeed { get; }
    public int HorsePower { get; }
    
    private Engine Engine { get; }

    public SuperCar(string make, string model, int year, decimal price, int topSpeed, int horsePower, Engine engine)
        : base(make, model, year, price)
    {
        TopSpeed = topSpeed;
        HorsePower = horsePower;
        Engine = engine;
    }

    public string openExhaust()
    {
        if (IsExhaustOpen)
        {
            return "Exhaust is already open!";
        }
        IsExhaustOpen = true;
        return "Exhaust opened! *car sounds louder*";
    }

    public string closeExhaust()
    {
        if (!IsExhaustOpen)
        {
            return "Exhaust is already closed!";
        }
        IsExhaustOpen = false;
        return "Exhaust closed! *car sounds quieter*";
    }

    public string launchControl()
    {
        return "Launch control activated! *car accelerates rapidly*";
    }

    public override string revEngine()
    {
        if (IsExhaustOpen)
        {
            return "VROOOOOOOOOM *paap paap paap*";
        } else 
        return "vrooom!";
    }

    public void StartEngine()
    {
        Engine.StartEngine();
    }
}