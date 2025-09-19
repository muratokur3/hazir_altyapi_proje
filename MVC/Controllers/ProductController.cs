using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace MVC.Controllers;

public class ProductController : Controller
{
    private readonly HttpClient _httpClient;

    public ProductController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("api");
    }

    public async Task<IActionResult> Index()
    {
        var response = await _httpClient.GetAsync("Product/GetAllProducts");
        if (response.IsSuccessStatusCode)
        {
            string apiResponse = await response.Content.ReadAsStringAsync();
            var products = JsonConvert.DeserializeObject <List<ProductViewModel>>(apiResponse);
            ProductListViewModel productListViewModel = new ProductListViewModel { Products = products };

            return View(productListViewModel);
        }
        return View(new ProductListViewModel());
    }

    public async Task<IActionResult> CreateProduct()
    {

        var response = await _httpClient.GetAsync("Category/GetAllCategories");
        if (response.IsSuccessStatusCode)
        {
            string apiResponse = await response.Content.ReadAsStringAsync();
            var categories = JsonConvert.DeserializeObject<List<CategoryViewModel>>(apiResponse);
            ViewBag.Categories = categories;
        }
        else
        {
            ViewBag.Categories = new List<CategoryViewModel>();
        }

        return View(new CreateProductDto());
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(CreateProductDto model)
    {
        if (ModelState.IsValid)
        {

            var jsonContent = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Product/CreateProduct", jsonContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError(string.Empty, "An error occurred while creating the product.");
        }

        var categoryResponse = await _httpClient.GetAsync("Category/GetAllCategories");
        if (categoryResponse.IsSuccessStatusCode)
        {
            string apiResponse = await categoryResponse.Content.ReadAsStringAsync();
            var categories = JsonConvert.DeserializeObject<List<CategoryViewModel>>(apiResponse);
            ViewBag.Categories = categories;
        }
        else
        {
            ViewBag.Categories = new List<CategoryViewModel>();
        }

        return View(model);
    }

    public async Task<IActionResult> ProductDetail(int id)
    {
        var response = await _httpClient.GetAsync($"Product/GetProductById?id={id}");
        if (response.IsSuccessStatusCode)
        {
            string apiResponse = await response.Content.ReadAsStringAsync();
            var product = JsonConvert.DeserializeObject<ProductViewModel>(apiResponse);

            return View(product);
        }

        return NotFound("Product not found.");
    }

}
