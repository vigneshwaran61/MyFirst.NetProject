using AspNetCoreGeneratedDocument;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using wahab.models;
using wahab.Models;
    using Microsoft.AspNetCore.Mvc;
using DinkToPdf;
using DinkToPdf.Contracts;


namespace wahab.Controllers;

public class ProfileController : Controller
{
    private readonly IProfileservice s;
    private readonly SentOtp send;

    private readonly PDFService genpdf;

    private readonly IServiceAPI serviceAPI;

    private readonly VerifyOtp verify;
    private readonly IWebHostEnvironment IWebhost;



    public ProfileController(IWebHostEnvironment webHost,IProfileservice service,SentOtp send_, VerifyOtp verify_,IServiceAPI Myapi, PDFService _genpdf)
    {
        IWebhost=webHost;
        s = service;
        send = send_;
        verify = verify_;
        genpdf = _genpdf;
        serviceAPI = Myapi;
    }



    [Authorize]
    public IActionResult Index()
    {
    
        String? username = User.Identity.Name;
        if (String.IsNullOrEmpty(username))
        {
            return View();
        }

        ViewBag.greeting=username;

         var user = s.Getimgpath(username);
        if (user == null){
            return Content("here come the issue");
        }
         
         var viewModel = new ProfileMainModel()
         {
             Profile =user
         };
         
        return View( viewModel);
    }

/// <summary>
///                   SIGN OUT BLOCK !!
/// </summary>
/// <returns></returns>

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Logout()
    {
        await
        HttpContext.SignOutAsync("mycookieAuth");
        return RedirectToAction("index","Home");
    }


/// <summary>
///             IMAGE RETRIEVE + SAVE LOCALLY !!
/// </summary>
/// <returns></returns>
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Uploadimg(IFormFile image)
    {
        if(image==null || image.Length == 0)
        {
            ModelState.AddModelError("image","Image not fetched, choose image again!");
            return RedirectToAction("index","Profile");
        }
        if (image.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError("image"," File(Image) too large");
            return RedirectToAction("index","Profile");
        }
        var Extension = Path.GetFileName(image.FileName).ToLower();
        var UploadsFolder=Path.Combine(IWebhost.WebRootPath,"upload/profile");
        var filename=Guid.NewGuid() + Extension;
        var Filepath = Path.Combine(UploadsFolder,filename);
        using (var streams = new FileStream(Filepath, FileMode.Create))
        {
            await image.CopyToAsync(streams);
        }
        var relativepath = "upload/profile/"+filename;
        var Us = User.Identity.Name;
        
        TempData["save_Success"] = s.Uploadimg(Us,relativepath);
        return RedirectToAction("index","profile");

}



/// <summary>
///           MOBILE NUMBER ADDING  ( OTP SEND )
/// </summary>
/// <param name="prof"></param>
/// <returns></returns>
[HttpPost]
    public async Task<IActionResult> Addmobile(ProfileMainModel prof)
    {

        if(prof.Profile.MobileNumber !=null && HttpContext.Session.GetString("status")=="no")
        {


// otp sending block!
            TempData["mobile"] = prof.Profile.MobileNumber;
            HttpContext.Session.SetString("mobile",prof.Profile.MobileNumber.ToString());
           String Msg= await send.Sender(Convert.ToString(prof.Profile.MobileNumber));
            Console.WriteLine(Msg);
            HttpContext.Session.SetString("id",Msg);
            HttpContext.Session.SetString("status","yes");
            Console.WriteLine(HttpContext.Session.GetString("status"));
            TempData["sent"]="OTP SENT To Your Number";
            return RedirectToAction("index","profile");


        }
        return RedirectToAction("index","profile");
    }


/// <summary>
///           OTP VERIFY BLOCK !
/// </summary>
/// <param name="otp"></param>
/// <returns></returns>
[HttpPost]
    public async Task<object> VerifyOtp(String otp)
    {
        String dummy = await verify.Verifier(HttpContext.Session.GetString("id"),otp);
        if (dummy == "True"){

             String mobilenum="uk-"+HttpContext.Session.GetString("mobile");
                if (s.Addmobile(mobilenum, User.Identity.Name))
                {
                    Console.WriteLine("mobile number save Done");
                }
                TempData["verified"]="Your mobile number Verified successfuly";
                HttpContext.Session.SetString("status","verified");
            return Json(new {success = true});
        
        }
       return Json(new {success=false, messsage = "Invalid OTP"});
    }

/// <summary>
///            BASIC DETAILS UPDATE !!
/// </summary>
/// <param name="profile"></param>
/// <returns></returns>
    public async Task<object> Edit([FromBody] UpdateProfile profile)
    {
    
        
        switch (profile.Column)
        {
            case "username":
                    if(s.UpdateBasicDetails(profile.Detail,profile.Column,User.Identity.Name)) {return Json(new{success = true, redirecturl= Url.Action("login","Home")});}
                    break;

            case "fname":
                    if(s.UpdateBasicDetails(profile.Detail,profile.Column,User.Identity.Name)) {return Json(new{success = true});}
                    break;

            case "lastname":
                 if(s.UpdateBasicDetails(profile.Detail,profile.Column,User.Identity.Name)) {return Json(new{success = true});}
                    break;

             case "email":
                 if(s.UpdateBasicDetails(profile.Detail,profile.Column,User.Identity.Name)) {return Json(new{success = true});}
                    break;

            default:
                 Console.WriteLine("not found");
                 break;

        }
        return Json(new {success=false, messsage = "Invalid OTP"});
        
}

/// <summary>
///             # API  GET CALL TO OPEN API (JSONPLACEHOLDER)
/// </summary>
/// <returns></returns>
public  async Task<IActionResult> APITansil() {
        

            var Data = await serviceAPI.API1();
            String? username = User.Identity.Name;
             var user = s.Getimgpath(username);

            var model = new ProfileMainModel{
            Response = Data,
            Profile = user
        };

            return View("index",model);


    }
/// <summary>
///              API POST CALL TO JSONPLACEHOLDER
/// </summary>
/// <returns></returns>
public async Task<IActionResult> APIPosts()
    {
        var Data = new APIPostDto
        {
            userid= 3,
            title = " ninnuk koori varnum - varnum",
            body = "Ippaadalai iyatriyavar Ki.Pi.Kalingamuthu adigalar aavaar."
        };


        var result = await serviceAPI.PostAPIUposts(Data);

        if (result == null)
        {
            Console.WriteLine("failed to 'POST' the post");
        }

        return Json(result);
    }

public IActionResult PDFGeneration()

    {
        var user= new PDFDto
        {
            Email= "Vignesh009@gmail.com",
            Username= "Vignesh009",
            lastname = "H",
            firstname = "Vigneshwaran"
        };

        var PdfBytes = genpdf.GenerateAccountPdf(user);

        return File(PdfBytes,"application/pdf", "Accountdetails.pdf");



    }
}