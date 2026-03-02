using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
public class LoginModel
{
     
    [Remote("CheckUser1","Home",ErrorMessage ="Username does not exist!")]
    [MinLength(6)]
    public String? Username{set;get;}

    public String Email{ get; set;}

    [Required]
    
    public String Password{ get; set;}


    public String UCaptcha{get;set;}
}