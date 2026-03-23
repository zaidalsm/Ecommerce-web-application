namespace FinalProject.Models
{
    public class ProductProperties
    {
        public int Id { get; set; } 

        public string Category { get; set; } // can be null!
                                              // e.g., "TShirt", "Tote"

        public string Name { get; set; } 

        public string? Description { get; set; }

        public string ImageFile { get; set; }

        public decimal Price { get; set; }

        public bool HasSizes { get; set; } // S / M / L
    }
}
