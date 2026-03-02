using System.Security.Cryptography;
using Oracle.ManagedDataAccess.Client;

public class ProfileRepo : IProfileRepo
{
       private readonly String _connectionString;

    public ProfileRepo(IConfiguration config)
    {
        _connectionString=config.GetConnectionString("OracleDb");

    }
    public String Uploadpath(String Username, String Filepath)
    {
        using var con = new OracleConnection(_connectionString);

        con.Open();

        const String Sql = @"UPDATE USERS SET PROFILE_IMAGE_PATH = :filepath WHERE USERNAME = :Username";

        using var cmd = new OracleCommand(Sql,con);

        cmd.Parameters.Add(new OracleParameter("filepath",Filepath));
        cmd.Parameters.Add(new OracleParameter("Username",Username));

        try
        {
            cmd.ExecuteNonQuery();
        }
        catch(Oracle.ManagedDataAccess.Client.OracleException execption)
        {
            Console.WriteLine("oracle exception found here");
            Console.WriteLine(execption.Message);
            throw;
        }
        return " Save Success ";

     }

     public ProfileSubModel Getimgpath(String Username)
    {

         using var con = new OracleConnection(_connectionString);

        con.Open();

        const String Sql = @"SELECT FNAME,LASTNAME,USERNAME,EMAIL,PROFILE_IMAGE_PATH,MOBILE_NUMBER FROM USERS WHERE USERNAME= :username";

        using var cmd = new OracleCommand(Sql,con);

        cmd.Parameters.Add(new OracleParameter("username",Username));

        var Reader = cmd.ExecuteReader();

        while (Reader.Read())
        {
        
            var dummy= new ProfileSubModel
            {
                Firstname = Reader.GetString(0),
                Lastname = Reader.GetString(1),
                Username = Reader.GetString(2),
                Email = Reader.IsDBNull(3) ? null :  Reader.GetString(3),
                Imagepath = Reader.IsDBNull(4) ? null : Reader.GetString(4),
                
                MobileNumber = Reader.IsDBNull(5) ? null: Reader.GetString(5)
        };

        return dummy;

    }
    return null;
}

public int Addmobile(String mobilenum,String username)
    {
    
        using var con = new OracleConnection(_connectionString);
        con.Open();

        const String sql=@"UPDATE USERS SET MOBILE_NUMBER = :num WHERE USERNAME= :us";

        using var cmd = new OracleCommand(sql,con);

        cmd.Parameters.Add(new OracleParameter("num",mobilenum));

        cmd.Parameters.Add(new OracleParameter("us",username));
        try
        {
            int result = cmd.ExecuteNonQuery();
            if (result == 1)
            {
                return 1;
            }
        }
        catch(Oracle.ManagedDataAccess.Client.OracleException ex)
        {
            Console.WriteLine(ex.Message);
        }
        return -1;
    }


     public bool UpdateBasicDetails(String Detail,String Column,String Identity_)
    {
        using var con = new OracleConnection(_connectionString);
        con.Open();

         String Sql=$@"UPDATE USERS SET {Column.ToUpper()} = :detail WHERE USERNAME= :identity_";

        using var cmd = new OracleCommand(Sql,con);

        cmd.Parameters.Add(new OracleParameter("detail",Detail));
        cmd.Parameters.Add(new OracleParameter("identity_",Identity_));

        try
        {
            int result = cmd.ExecuteNonQuery();
            if (result == 1)
            {
                return true;
            }
        }
        catch(Oracle.ManagedDataAccess.Client.OracleException ex)
        {
            Console.WriteLine(ex.Message);
        }
        return false;
    }
}