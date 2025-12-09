namespace My_Project.DTO_S;
public class SupplyItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class SupplyCreateDto
    {
        public int SupplierId { get; set; }
        public DateTime Date { get; set; }
        public List<SupplyItemDto> Items { get; set; } = new();
    }

    public class SupplyDto
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public DateTime Date { get; set; }
        public List<SupplyItemDto> Items { get; set; } = new();
    }

