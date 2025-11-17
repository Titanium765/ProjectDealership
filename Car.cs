class Car
    {

    public string Make { get; }
    public string Model { get; }
    public int Year { get;  }
    public decimal Price { get; set; }

    public Car(string make, string model, int year, decimal price)
    {
        Make = make;
        Model = model;
        if (year < 0 || year > DateTime.Now.Year)
        {
            throw new ArgumentOutOfRangeException(nameof(year), "Year must be between 0 and the current year.");
        } else {
        Year = year;
        }
        Price = price;
    }


    public virtual String revEngine()
    {
        return "Vroom Vroom!";
    }

    public override string ToString()
    {
        return $"{Year} {Make} {Model} - ${Price}";
    }
    
}