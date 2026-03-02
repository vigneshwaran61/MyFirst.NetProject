using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace wahab.models;

public class RegisterModel
{
    [Required]
    public String Fname {get; set;}
    
    public String? Midname {get; set;}

    

    public String Lname {get; set;}

    [Required]
    [Remote("CheckUser","Home",ErrorMessage ="Username Already Taken!")]
    [MinLength(6)]
    public String Username{set;get;}

    [Required]

    public String Password {get; set;}

    public String Cpassword {get; set;}

    public String Email {get; set;}

    public String UCaptcha {get; set;}
}