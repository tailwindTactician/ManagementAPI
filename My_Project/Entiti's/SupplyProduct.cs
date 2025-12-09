namespace My_Project.Entiti_s;

public class SupplyProduct
{
    public int SupplyId { get; set; }
    public Supply Supply { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
}