using DhandaiEnterprise.Models;
using DhandaiEnterprise.Services;
using Microsoft.AspNetCore.Mvc;
namespace DhandaiEnterprise.Controllers;

public class ProductsController (IProductService service) : Controller
{
    public async Task<IActionResult> Index ()
    {
       return View( await service.All() );
    }
    public async Task<IActionResult> Details (int id) {
        var p = await service.Get( id ); 
        return p == null ? NotFound() : View( p ); 
    }
    public IActionResult Create () { 
        return View( "Form", new Product() );
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create (Product p) {
        if (!ModelState.IsValid) 
            return View( "Form", p ); 
        await service.Save( p ); 
        return RedirectToAction( nameof( Index ) );
    }
    public async Task<IActionResult> Edit (int id) { 
        var p = await service.Get( id ); 
        return p == null ? NotFound() : View( "Form", p );
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit (Product p) { 
        if (!ModelState.IsValid) 
            return View( "Form", p ); 
        await service.Save( p ); 
        return RedirectToAction( nameof( Index ) );
    }
    public async Task<IActionResult> Existing () { 
        return View( await service.Options() );
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Existing (Product p)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Error = "Complete all fields.";
            return View( await service.Options( p.ProductName, p.ProductType ) );
        }
        p.Id = 0; await service.Save( p ); return RedirectToAction( nameof( Index ) );
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete (int id) { 
        await service.Delete( id );
        return RedirectToAction( nameof( Index ) );
    }
    [HttpGet]
    public async Task<IActionResult> Types (string name) { 
        return Json( (await service.Options( name )).Types );
    }  
    [HttpGet]
    public async Task<IActionResult> Variants (string name, string type) { 
        return Json( (await service.Options( name, type )).Products );
    }
    [HttpGet]
    public async Task<IActionResult> ProductNumbers (string name, string type)
    {
        return Json( (await service.Options( name, type )).Products.Select( x => x.ProductNo ).Distinct().OrderBy( x => x ) );
    }

    [HttpGet]
    public async Task<IActionResult> PurchaseOrders (string name, string type, string productNo)
    {
        return Json( (await service.Options( name, type )).Products.Where( x => x.ProductNo == productNo ).Select( x => x.PoNo ).Distinct().OrderBy( x => x ) );
    }

    [HttpGet]
    public async Task<IActionResult> ProductDetail (string name, string type, string productNo, string poNo)
    {
        return Json( (await service.Options( name, type )).Products.FirstOrDefault( x => x.ProductNo == productNo && x.PoNo == poNo ) );
    }
}
