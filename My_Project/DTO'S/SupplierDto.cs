namespace My_Project.DTO_S;


    public class SupplierCreateDto
    {
        public string CompanyName { get; set; } = null!;
        public string? ContactEmail { get; set; }
        public string? Phone { get; set; }
    }

    public class SupplierDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = null!;
        public string? ContactEmail { get; set; }
        public string? Phone { get; set; }
    }

