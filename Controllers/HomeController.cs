using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.Http.Headers;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class HomeController(IHttpClientFactory httpClientFactory) : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [Authorize("read")]
    public IActionResult Read()
    {
        return View("Index", "allowed to read");
    }

    [Authorize("write")]
    public IActionResult Write()
    {
        return View("Index", "allowed to write");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult AccessDenied()
    {
        ViewData["Message"] = "Insufficient permissions.";
        return View();
    }

    [Authorize(Policy = "read")]
    public async Task<IActionResult> InvokeJwtSample()
    {

        var token = await HttpContext.GetTokenAsync("access_token");
        Console.WriteLine("The token is {0}", token);
        var httpClient = httpClientFactory.CreateClient("jwt");
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var values = await httpClient.GetStringAsync("/jwt");
        return View("InvokeService", values);
    }

    [HttpPost]
    public async Task<IActionResult> LogOff()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Index), "Home");
    }

}