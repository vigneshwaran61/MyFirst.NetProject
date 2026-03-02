
using wahab.models;

public interface IAccRepo
{
    public String RegUser(RegisterModel regmod);

    public RegisterModel Login(LoginModel regmod);

    public bool UserExistCheck(String User);
    
}