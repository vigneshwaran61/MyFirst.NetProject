using System.ComponentModel.DataAnnotations;

public class ProfileMainModel
{
    [Required(ErrorMessage ="please select an image ")]
    public IFormFile image{get; set;}
    public ProfileSubModel Profile {get; set;}

    public List<APIGetDataModel> Response{get; set;}
}