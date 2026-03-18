using DataAnnotations_LPV2.Models;
using Microsoft.AspNetCore.Mvc;

namespace DataAnnotations_LPV2.Controllers;

public class ClientePremiumController : Controller
{
    [HttpGet]
    public IActionResult Cadastrar()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Cadastrar(ClientePremiumViewModel clientePremium)
    {
        if (!ModelState.IsValid)
        {
            return View(clientePremium);
        }

        return RedirectToAction("Sucesso");
    }

    [HttpGet]
    public IActionResult Sucesso()
    {
        return View();
    }
}