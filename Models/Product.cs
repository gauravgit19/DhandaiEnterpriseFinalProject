using System.ComponentModel.DataAnnotations;
namespace DhandaiEnterprise.Models;

public class Product
{
    public int Id
    {
        get;
        set;
    }
    [Required, StringLength( 100 ), Display( Name = "Product Name" )]
    public string ProductName
    {
        get;
        set;
    } = "";
    [Required, StringLength( 100 ), Display( Name = "Product Type" )]
    public string ProductType
    {
        get;
        set;
    } = "";
    [Required, StringLength( 60 ), Display( Name = "Product No." )]
    public string ProductNo
    {
        get;
        set;
    } = "";
    [Required, StringLength( 20 ), Display( Name = "HSN Code" )]
    public string HsnCode
    {
        get;
        set;
    } = "";
    [Required, StringLength( 50 ), Display( Name = "PO No." )]
    public string PoNo
    {
        get;
        set;
    } = "";
    [Range( 0.01, 999999999 ), DataType( DataType.Currency )]
    public decimal Rate
    {
        get;
        set;
    }
}