using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.DTOs.Category;
public class CreateCategoryDto
{
    public string Name { get; set; }
    public int? ParentCategoryId { get; set; } 
}
