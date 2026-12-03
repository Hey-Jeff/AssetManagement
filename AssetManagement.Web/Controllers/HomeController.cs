using Microsoft.AspNetCore.Mvc;
namespace AssetManagement.Web.Controllers;
public class HomeController(IHttpClientFactory clients) : Controller
{
    public async Task<IActionResult> Index()
    {
        try { using var response = await clients.CreateClient("AssetApi").GetAsync("health"); ViewBag.Api = response.IsSuccessStatusCode ? "Conectada" : "No disponible"; }
        catch (HttpRequestException) { ViewBag.Api = "No disponible"; }
        catch (TaskCanceledException) { ViewBag.Api = "No disponible"; }
        return View();
    }
}
