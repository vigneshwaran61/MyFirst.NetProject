using System.Data.Common;
using Microsoft.AspNetCore.Identity;
using Oracle.ManagedDataAccess.Client;
using wahab.models;

public class AccRepo : IAccRepo
{
    private readonly String _connectionString;

    public AccRepo(IConfiguration config)
    {
        _connectionString=config.GetConnectionString("OracleDb");

    }
    public String RegUser(RegisterModel regmod)
    {
        Console.WriteLine("from repo reg");
        using var con=new OracleConnection(_connectionString);
        con.Open();
        const String sql=@"INSERT INTO USERS(FNAME,MIDNAME,LASTNAME,USERNAME,PASS,EMAIL) VALUES(:fn,:mn,:ln,:us,:pass,:email)";
        using var cmd= new OracleCommand(sql,con);
        cmd.Parameters.Add(new OracleParameter("fn",regmod.Fname));
        cmd.Parameters.Add(new OracleParameter("mn",regmod.Midname));
        cmd.Parameters.Add(new OracleParameter("ln",regmod.Lname));
        cmd.Parameters.Add(new OracleParameter("us",regmod.Username));
        cmd.Parameters.Add(new OracleParameter("pass",regmod.Password));
        cmd.Parameters.Add(new OracleParameter("email",regmod.Email));
        try{
            cmd.ExecuteNonQuery();
        }
        catch(Oracle.ManagedDataAccess.Client.OracleException ex)
        {
            Console.WriteLine("Oracle error");
            Console.WriteLine(ex.Message);
            Console.WriteLine("Error code:",ex.Number);
            throw;
        }
        return "registration success";
    }

    public RegisterModel Login(LoginModel regmod)
    {
        using var con= new OracleConnection(_connectionString);
        con.Open();
        const String sql=@"SELECT USERNAME,PASS FROM USERS WHERE (USERNAME= :us OR EMAIL= :email)";

        using var cmd= new OracleCommand(sql,con);
        cmd.Parameters.Add(new OracleParameter("us",regmod.Username));
        cmd.Parameters.Add(new OracleParameter("email",regmod.Email));
        
        try
        {
        using var reader=cmd.ExecuteReader();
        if (reader.Read())
        {
            RegisterModel Data=new RegisterModel();

                Data.Username = reader.GetString(0);
                Data.Password = reader.GetString(1);
                Console.WriteLine("pacha poi");
            return Data;
                
        }
        else
        {
            Console.WriteLine("yess nal dhan");
            return null;
        }
        }
        catch(Oracle.ManagedDataAccess.Client.OracleException ex)
        {
            Console.WriteLine("Oracle error");
            Console.WriteLine(ex.Message);
            throw;
        }
       

    }

    public bool UserExistCheck( string user)
    {
         using var con= new OracleConnection(_connectionString);
        con.Open();
        const String sql=@"SELECT USERNAME FROM USERS WHERE USERNAME= :us";

        using var cmd= new OracleCommand(sql,con);
        cmd.Parameters.Add(new OracleParameter("us",user));
        try
        {
        using var reader=cmd.ExecuteReader();
        if (reader.Read())
        {
            Console.WriteLine(true);
            return true;
        }
        else
        {
            Console.WriteLine(false);
            return false;
        }
        }
        catch(Oracle.ManagedDataAccess.Client.OracleException ex)
        {
            Console.WriteLine("Oracle error");
            Console.WriteLine(ex.Message);
            throw;
        }

    }
}