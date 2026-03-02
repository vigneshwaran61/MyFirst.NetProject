using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using wahab.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using wahab.models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace wahab.Controllers;

public class HomeController : Controller
{
    private readonly  IServiceregister _service;
    public HomeController(IServiceregister service)
    {
        _service=service;
    }
    public IActionResult Index()
    {
        if (User.Identity.Name != null)
        {

            return RedirectToAction("index","profile");
        }
        else
        {
            return View();
        }
        
    }

    public IActionResult Privacy()
    {
        return View();
    }

// REGISTER @post

    [HttpPost]
    public IActionResult Register(RegisterModel regmod )
    {
        var pass=true;
        char[] SpecialChars={'@','&','!','#','$','%','^','*'};
        if(regmod.Fname==null)
        {
            ModelState.AddModelError("Fname","First name must not be Null");
            
        }
        else if (regmod.Fname.Length < 4)
        {
            ModelState.AddModelError("Fname"," First name  should have atleast 4 characters");
        }
        if(regmod.Lname==null)
        {
             ModelState.AddModelError("Lname","last name must not be Null");
        }
        if (!ModelState.IsValid)
        {
            
            return View();
        }
        if (regmod.Username== null)
        {
           ModelState.AddModelError("Username"," Username must not be Null and should have atleast 6 characters"); 
        }
       
        if (regmod.Password == null)
        {
            ModelState.AddModelError("Password","Password should not be empty");
        }
        else if(regmod.Password!= null)
        {
            pass=SpecialChars.Any(s=>regmod.Password.Contains(s));
             if(!pass){
            ModelState.AddModelError("Password","password must include one special character");
        }
        }
       if(regmod.Cpassword==null) ModelState.AddModelError("Cpassword","Confirm password should not be empty");
       if(regmod.Cpassword!=regmod.Password) ModelState.AddModelError("Cpassword","Both password should be same");
                 
        var savedcaptcha=HttpContext.Session.GetString("Captcha");
        if(!String.Equals(regmod.UCaptcha,savedcaptcha))
        {
            Console.WriteLine("i am here bro");
            ModelState.AddModelError("Ucaptcha","Invalid Captcha");
            var _Captcha= GenerateCaptcha();
            ViewBag.Captcha=_Captcha;
            HttpContext.Session.SetString("Captcha",_Captcha);
            return View();
        }
        // bool usercheck= _service.userCheck(regmod.Username);
        // ViewBag.Usercheck = usercheck;
        if (_service.userCheck(regmod.Username))
        {
            ModelState.AddModelError("Username","The username is already exist, choose a different one  !");
        }
        else
        {

          Console.WriteLine("from controller reg");
        String status= _service.UserCreation(regmod);
        TempData["success"]=status + " Proceed with your login!";
        return RedirectToAction("Login","Home");
        }
      return View();
    }
    public IActionResult Register()
    {
        var Captcha = GenerateCaptcha();
        HttpContext.Session.SetString("Captcha",Captcha);
        ViewBag.Captcha= Captcha;
        return View();
    }
    private string GenerateCaptcha()
    {
        const String chars="Aabcdefghijklmnopqrstuvwxyz123456789BCDEFGHIJKLMNOPQRSTUVWXYZ";
        var random =new Random();
        return new string(Enumerable.Range(0,5).Select(x=>chars[random.Next(chars.Length)]).ToArray());

    }

    // Login
    [HttpPost]
    public async Task<IActionResult> Login(LoginModel regmod)
    {
        
        String? savedcaptcha=HttpContext.Session.GetString("Captcha");
        Console.WriteLine("shity");
        if(!String.Equals(regmod.UCaptcha,savedcaptcha))
        {
            ModelState.AddModelError("Ucaptcha","Invalid Captcha");
            var _Captcha= GenerateCaptcha();
            ViewBag.Captcha=_Captcha;
            HttpContext.Session.SetString("Captcha",_Captcha);
            return View();
        }
        if (_service.Login(regmod) == 4)
        {
            ModelState.AddModelError("Username","Username not Found  , may be it were Never registered with us ");
              var _Captcha= GenerateCaptcha();
            ViewBag.Captcha=_Captcha;
            HttpContext.Session.SetString("Captcha",_Captcha);
            
        }
        if (_service.Login(regmod) == 2)
        {
            ModelState.AddModelError("Password","Password is wrong , Check your Password !");
              var _Captcha= GenerateCaptcha();
            ViewBag.Captcha=_Captcha;
            HttpContext.Session.SetString("Captcha",_Captcha);
            return View();
        }
        if (_service.Login(regmod)==0)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,regmod.Username)

                // new Claim(ClaimTypes.Email,regmod.Email)
            };
            var Identity = new  ClaimsIdentity(claims,"mycookieAuth");
            var principal = new ClaimsPrincipal(Identity);

            await
            HttpContext.SignInAsync("mycookieAuth", principal);
            HttpContext.Session.SetString("status","no");
            TempData["Loginsuccess"]="true";
            return RedirectToAction("index","profile");

        }
        return View();
    }



    //get
    public IActionResult Login()
    {
         var Captcha = GenerateCaptcha();
        HttpContext.Session.SetString("Captcha",Captcha);
        ViewBag.Captcha= Captcha;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult CheckUser( String Username)
    {
        var exist = _service.userCheck(Username);
        if (exist)
        {
            return Json(false);
        }
        else
        {
            return Json(true);
        }
    }


    public IActionResult CheckUser1(String Username)
    {
        var exist = _service.userCheck(Username);
        if (exist)
        {
            return Json(true);
        }
        else
        {
            return Json(false);
        }
    }
}

