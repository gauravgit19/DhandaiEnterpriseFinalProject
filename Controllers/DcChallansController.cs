using System.Net;
using System.Text;
using DhandaiEnterprise.Models;
using DhandaiEnterprise.Services;
using Microsoft.AspNetCore.Mvc;
namespace DhandaiEnterprise.Controllers;

public class DcChallansController (IDcChallanService dcService, IProductService productService, IConfiguration config) : Controller
{
    public async Task<IActionResult> Index () { 
        return View( await dcService.All() ); 
    }
    public async Task<IActionResult> Create () { 
        ViewBag.Products = await productService.All(); 
        return View( "Form", new DcEditVm { DcNo = await dcService.NextNo() } ); 
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create (DcEditVm vm) {
        if (!ModelState.IsValid) {
            ViewBag.Products = await productService.All(); 
            return View( "Form", vm ); 
        }
        try {
            return RedirectToAction( nameof( Details ), 
                new { id = await dcService.Save( vm ) } );
        } catch (Exception e) {
            ModelState.AddModelError( "", e.Message );
            ViewBag.Products = await productService.All(); 
            return View( "Form", vm );
        }
    }
    public async Task<IActionResult> Edit (int id) { 
        var d = await dcService.Get( id );
        if (d == null) return NotFound();
        ViewBag.Products = await productService.All(); 
        return View( "Form", 
            new DcEditVm { Id = d.Id, 
                Date = d.Date, 
                DcNo = d.DcNo,
                EwayBillNo = d.EwayBillNo, 
                Items = d.Items.Select( x =>
                new DcItemVm { 
                    ProductId = x.ProductId, 
                    Quantity = x.Quantity,
                    Nos = x.Nos,
                    Description = x.Description 
                } 
                ).ToList() } );
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit (DcEditVm vm) {
        ViewBag.Products = await productService.All();
        if (!ModelState.IsValid) return View( "Form", vm );
        return RedirectToAction( nameof( Details ),
            new { id = await dcService.Save( vm ) } );
    }
    public async Task<IActionResult> Details (int id) { 
        var d = await dcService.Get( id ); 
        if (d == null) return NotFound(); 
        ViewBag.Summary = dcService.Summary( d ); 
        ViewBag.Company = config.GetSection( "Company" ); 
        return View( d ); 
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete (int id) {
        await dcService.Delete( id ); 
        return RedirectToAction( nameof( Index ) );
    }
    public async Task<IActionResult> Download (int id) {
        var d = await dcService.Get( id );
        if (d == null) return NotFound(); 
        var s = dcService.Summary( d ); 
        string E (string? x) => WebUtility.HtmlEncode( x ?? "" );
        var html = $"<html><head><meta charset='utf-8'><style>body{{font-family:Arial;margin:35px}}table{{width:100%;border-collapse:collapse}}th,td{{border:1px solid #555;padding:7px}}h1{{text-align:center}}</style></head><body><h1>DC Challan</h1><p><b>DC:</b> {E( d.DcNo )} &nbsp; <b>Date:</b> {d.Date:dd-MM-yyyy}</p><table><tr><th>Product</th><th>Type</th><th>No.</th><th>HSN</th><th>PO</th><th>Qty</th><th>Nos</th><th>Rate</th></tr>{string.Join( "", d.Items.Select( x => $"<tr><td>{E( x.Product?.ProductName )}</td><td>{E( x.Product?.ProductType )}</td><td>{E( x.Product?.ProductNo )}</td><td>{E( x.Product?.HsnCode )}</td><td>{E( x.Product?.PoNo )}</td><td>{x.Quantity}</td><td>{x.Nos}</td><td>{x.Product?.Rate:N2}</td></tr>" ) )}</table><h3>E-way Bill Calculation</h3><table><tr><th>HSN Code</th><th>Quantity</th><th>Total Amount</th></tr>{string.Join( "", s.Select( x => $"<tr><td>{E( x.HsnCode )}</td><td>{x.Quantity}</td><td>{x.TotalAmount:N2}</td></tr>" ) )}</table><script>window.print()</script></body></html>"; return File( Encoding.UTF8.GetBytes( html ), "text/html", $"{d.DcNo}.html" ); 
    }
}
