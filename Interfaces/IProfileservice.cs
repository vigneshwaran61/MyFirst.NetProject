public interface IProfileservice
{
    public String Uploadimg(String username, String Filepath);

    public ProfileSubModel Getimgpath(String Username);

    public bool Addmobile(String mobilenum,String username);

    public bool UpdateBasicDetails(String Detail,String Column,String Identity_);
}