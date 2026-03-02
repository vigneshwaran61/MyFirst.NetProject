
using wahab.models;
using Microsoft.AspNetCore.Identity;

namespace wahab.Services;

public class ServiceRegister : IServiceregister

{

    private readonly  IAccRepo _repo;

    public ServiceRegister(IAccRepo repo)
    {
        _repo=repo;
    }


    //user creation 
    public String UserCreation(RegisterModel regmod){

          var Hasher = new PasswordHasher<object>();
            String Hashedpassword =  Hasher.HashPassword(null,regmod.Password); 
            regmod.Password=Hashedpassword;

        String status=_repo.RegUser(regmod);
        return status;

    }


//Login module
    public int Login(LoginModel regmod)
    {
        if (userCheck(regmod.Username))
        {
            Console.WriteLine("asdrxctfgvbhjkm");
            var Data = _repo.Login(regmod);
        int flagger=0;


        //Hahing + verify block 
        // start
        if (Data != null)
        {
              var Hasher = new PasswordHasher<RegisterModel>();

        String Hashedpassword =  Hasher.HashPassword(null,regmod.Password); 
        if(Hasher.VerifyHashedPassword(null,Data.Password,regmod.Password)==PasswordVerificationResult.Failed)
        {
            return flagger=2;
        }
        //hashing end
        }
        return flagger;
        }
        else{
            Console.WriteLine("drfygtuyihuj");
             return 4;}
  
       
        
    
    }

//user-Exist check 
    public bool userCheck(String user)
    {
        return _repo.UserExistCheck(user);
    }

}