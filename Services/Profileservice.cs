public class Profileservice : IProfileservice
{
    private readonly IProfileRepo _Repo;


    public Profileservice(IProfileRepo repo)
    {
        _Repo=repo;
    }
    public String Uploadimg(String Username, String Filepath)
    {
        return _Repo.Uploadpath(Username,Filepath);
    }

    public ProfileSubModel Getimgpath(String Username)
    {
        var dummy=_Repo.Getimgpath(Username);
        return dummy;
    }

    public bool Addmobile(String mobilenum, String username)
    {
        if(_Repo.Addmobile(mobilenum,username) ==1)
        {
            return true;
        }

        else
        {
            return false;
        }
    }

     public bool UpdateBasicDetails(String Detail,String Column,String Identity_)
    {
        if (_Repo.UpdateBasicDetails(Detail, Column, Identity_))
        {
            return true;
        }
        return false;
    }
    
}