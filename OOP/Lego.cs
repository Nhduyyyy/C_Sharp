namespace OOP;

public class Lego
{
    // property
    public string Name { get; set; }
    public string Color { get; set; }
    public int Weight { get; set; }
    public int Price { get; set; }
    
    // constructor
    // làm hai constructor như dưới gọi là overload constructor (cùng tên hàm nhưng khác parameter)
    public Lego(string name, string color, int weight, int price)
    {
        Name = name;
        Color = color;
        Weight = weight;
        Price = price;
    }
    
    public Lego() {}

    public void PrintInfo()
    {
        Console.WriteLine($"Name: {Name}, Color: {Color}, Weight: {Weight}, Price: {Price}");
    }
}