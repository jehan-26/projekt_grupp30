namespace CykelService;

public class Bicycle
{
    public Bicycle(string model, bool isElectric)
    {
        Model = model;
        IsElectric = isElectric;
    }

    public string Model { get; set; }
    public bool IsElectric { get; set; }
    
}