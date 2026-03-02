using Oracle.ManagedDataAccess.Client;
using System.Data;

public class OracleRequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public OracleRequestLoggingMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task Invoke(HttpContext context)
    {
        var start = DateTime.UtcNow;

        var username = context.User?.Identity?.Name ?? "Anonymous";
        var ip = context.Connection.RemoteIpAddress?.MapToIPv4()    .ToString();
        var method = context.Request.Method;
        var path = context.Request.Path.ToString();

        await _next(context);

        var end = DateTime.UtcNow;

        var connectionString = _configuration.GetConnectionString("OracleDB");

        using var con = new OracleConnection(connectionString);
        using var cmd = con.CreateCommand();

        cmd.CommandText = @"
            INSERT INTO RequestLogs 
            (Username, IPAddress, Method, Path_, RequestTime, ResponseTime, StatusCode, DurationMs)
            VALUES 
            (:username, :ip, :method, :path, :requestTime, :responseTime, :statusCode, :duration)
        ";

        cmd.Parameters.Add(new OracleParameter("username", username));
        cmd.Parameters.Add(new OracleParameter("ip", ip));
        cmd.Parameters.Add(new OracleParameter("method", method));
        cmd.Parameters.Add(new OracleParameter("path", path));
        cmd.Parameters.Add(new OracleParameter("requestTime", start));
        cmd.Parameters.Add(new OracleParameter("responseTime", end));
        cmd.Parameters.Add(new OracleParameter("statusCode", context.Response.StatusCode));
        cmd.Parameters.Add(new OracleParameter("duration", (end - start).TotalMilliseconds));

        try
{
    await con.OpenAsync();
    await cmd.ExecuteNonQueryAsync();
}
catch (Exception ex)
{
    // DO NOT throw
    // Optionally log to console
    Console.WriteLine("Logging failed: " + ex.Message);
}
    }
}