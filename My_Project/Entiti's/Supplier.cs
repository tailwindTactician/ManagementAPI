namespace My_Project.Entiti_s;

public class Supplier
{
    public int Id { get; set; }
   
    public string CompanyName { get; set; } = null!;
  
    public string? ContactEmail { get; set; }
    public string? Phone { get; set; }
    public List<Supply> Supplies { get; set; } = new();
}