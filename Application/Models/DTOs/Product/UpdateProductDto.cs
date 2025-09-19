using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.DTOs.Product;
public class UpdateProductDto
{
    public int Id { get; set; } 
    public string Name { get; set; }
    public string ShortDescription { get; set; }
    public string Description { get; set; }
    public string SearchTerms { get; set; }
    public decimal Price { get; set; }
    public List<int> CategoryIds { get; set; }
}
