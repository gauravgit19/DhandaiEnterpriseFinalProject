using System.ComponentModel.DataAnnotations;
namespace DhandaiEnterprise.Models;

public class DcEditVm
{
    public int Id
    {
        get;
        set;
    }
    [DataType( DataType.Date )]
    public DateTime Date
    {
        get;
        set;
    } = DateTime.Today;
    [Display( Name = "DC No." )]
    public string DcNo
    {
        get;
        set;
    } = "";
    [Display( Name = "E-way Bill No." )]
    public string? EwayBillNo
    {
        get;
        set;
    }
    public List<DcItemVm> Items
    {
        get;
        set;
    } = new();
}
public class DcItemVm
{
    public int ProductId
    {
        get;
        set;
    }
    public decimal Quantity
    {
        get;
        set;
    }
    public int Nos
    {
        get;
        set;
    } = 1;
    public string? Description
    {
        get;
        set;
    }
}
public class EwaySummaryVm
{
    public string HsnCode
    {
        get;
        set;
    } = "";
    public decimal Quantity
    {
        get;
        set;
    }
    public decimal TotalAmount
    {
        get;
        set;
    }
}
public class ProductOptionsVm
{
    public List<string> Names
    {
        get;
        set;
    } = new();
    public List<string> Types
    {
        get;
        set;
    } = new();
    public List<Product> Products
    {
        get;
        set;
    } = new();
}