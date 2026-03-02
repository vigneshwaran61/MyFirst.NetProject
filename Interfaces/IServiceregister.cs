using wahab.models;

public interface IServiceregister
{
    public String UserCreation(RegisterModel regmod);

    public int Login(LoginModel regmod);

    public bool userCheck(String user);
}