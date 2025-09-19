namespace MVC.Models
{
    public class CreateProductDto
    {
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string Description { get; set; }
        public string SearchTerms { get; set; }
        public decimal Price { get; set; }
        public List<int> CategoryIds { get; set; }
    }
}
