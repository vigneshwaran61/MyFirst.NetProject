using System.ComponentModel.DataAnnotations;

public class ProfileSubModel
{
    
    public  String Firstname {get; set;}

    public String Lastname {get; set;}

    public String Username {get; set;}

    public String Email {get; set;}

    public String? Imagepath {get; set;}

    [RegularExpression(@"^[6-9]\d\d{9}$",ErrorMessage ="Ener 10 digit mobile number")]
    public String? MobileNumber {get; set;}

    public String otp{get; set;}
}