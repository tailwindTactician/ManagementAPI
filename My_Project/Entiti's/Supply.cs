namespace My_Project.Entiti_s;

public class Supply
{
    
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public DateTime Date { get; set; }
    public List<SupplyProduct> SupplyProducts { get; set; } = new();
}