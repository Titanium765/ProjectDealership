using System;

class Program
{
    public static void Main(string[] args)
    {
        Engine ferrariEngine = new FerrariV8();


        SuperCar SF90 = new SuperCar("Ferrari", "SF90 Stradale", 2025, 625000m,350, 1000, ferrariEngine);

        System.Console.WriteLine(SF90.revEngine());
        System.Console.WriteLine(SF90.openExhaust());
        System.Console.WriteLine(SF90.revEngine());
        SF90.StartEngine();
    }
}
