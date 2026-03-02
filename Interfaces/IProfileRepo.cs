 public interface IProfileRepo
{
    public String Uploadpath(String Username, String Filepath);

    public ProfileSubModel Getimgpath(String username);

    public int Addmobile(String mobilenum, String username);

    public bool UpdateBasicDetails(String Detail,String Column,String Identity_);


}