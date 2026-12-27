namespace CykelService;

public class Inventoryltem
{
    public Inventoryltem(int articleNumber, string name, string type, string unit, decimal price, int stock, int duration)
    {
        ArticleNumber = articleNumber;
        Name = name;
        Type = type;
        Unit = unit;
        Price = price;
        Stock = stock;
        Duration = duration;
    }

    public int ArticleNumber { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public string Unit { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int Duration { get; set; }
    
}