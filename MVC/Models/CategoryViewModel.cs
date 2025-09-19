namespace MVC.Models
{
    public class CategoryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? ParentCategoryId { get; set; }
        public List<CategoryViewModel> SubCategories { get; set; }
    }
}
