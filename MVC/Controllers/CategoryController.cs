using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using Newtonsoft.Json;

namespace MVC.Controllers;

public class CategoryController : Controller
{
    private readonly HttpClient _httpClient;

    public CategoryController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("api");
    }

    public async Task<IActionResult> Index()
    {
        var response = await _httpClient.GetAsync("Category/GetAllCategories");
        if (response.IsSuccessStatusCode)
        {
            string apiResponse = await response.Content.ReadAsStringAsync();
            var categories = JsonConvert.DeserializeObject<List<CategoryViewModel>>(apiResponse);
            var categoryListViewModel = new CategoryListViewModel { Categories = categories };

            return View(categoryListViewModel);
        }

        return View(new CategoryListViewModel());
    }
}