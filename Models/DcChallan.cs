using System.ComponentModel.DataAnnotations;
namespace DhandaiEnterprise.Models;

public class DcChallan
{
    public int Id
    {
        get;
        set;
    }
    [Required, DataType( DataType.Date )]
    public DateTime Date
    {
        get;
        set;
    } = DateTime.Today;
    [Required, StringLength( 30 ), Display( Name = "DC No." )]
    public string DcNo
    {
        get;
        set;
    } = "";
    [StringLength( 50 ), Display( Name = "E-way Bill No." )]
    public string? EwayBillNo
    {
        get;
        set;
    }
    public List<DcChallanItem> Items
    {
        get;
        set;
    } = new();
}
public class DcChallanItem
{
    public int Id
    {
        get;
        set;
    }
    public int DcChallanId
    {
        get;
        set;
    }
    public DcChallan? DcChallan
    {
        get;
        set;
    }
    [Required]
    public int ProductId
    {
        get;
        set;
    }
    public Product? Product
    {
        get;
        set;
    }
    [Range( 0.01, 999999999 )]
    public decimal Quantity
    {
        get;
        set;
    }
    [Range( 1, 999999 )]
    public int Nos
    {
        get;
        set;
    } = 1;
    [StringLength( 500 )]
    public string? Description
    {
        get;
        set;
    }
}