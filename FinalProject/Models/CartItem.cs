public class CartItem
{
    public int Id { get; set; }  // primary key

    public int ProductId { get; set; }
    public string Name { get; set; }
    public string ImageFile { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public string? Size { get; set; }
    public decimal Subtotal => UnitPrice * Quantity;
}
