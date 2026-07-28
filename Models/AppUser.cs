using System.ComponentModel.DataAnnotations;
namespace DhandaiEnterprise.Models;

public class AppUser
{
    public int Id
    {
        get;
        set;
    }
    [Required, StringLength( 80 )]
    public string UserName
    {
        get;
        set;
    } = "";
    [Required]
    public string PasswordHash
    {
        get;
        set;
    } = "";
    [Required, StringLength( 40 )]
    public string Role
    {
        get;
        set;
    } = "User";
    public bool IsActive
    {
        get;
        set;
    } = true;
}
public class LoginVm
{
    [Required]
    public string UserName
    {
        get;
        set;
    } = "";
    [Required, DataType( DataType.Password )]
    public string Password
    {
        get;
        set;
    } = "";
    public string? ReturnUrl
    {
        get;
        set;
    }
}
public class TokenRequest
{
    [Required]
    public string UserName
    {
        get;
        set;
    } = "";
    [Required]
    public string Password
    {
        get;
        set;
    } = "";
}