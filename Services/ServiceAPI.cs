using System.Xml.Schema;

public class ServiceAPI : IServiceAPI
{
    private readonly HttpClient _http;

    private readonly ILogger<ServiceAPI> logger;

    public ServiceAPI(HttpClient http,ILogger<ServiceAPI> newlogger)
    {
        _http=http;
        logger = newlogger;
    }

    public async Task<List<APIGetDataModel>> API1(){

         var response = await _http.GetAsync("https://jsonplaceholder.typicode.com/posts");
         if(response != null)
        {
            Console.WriteLine(response);
        }

        if (!response.IsSuccessStatusCode)
        {
            return new List<APIGetDataModel>();
        }

        return await response.Content.ReadFromJsonAsync<List<APIGetDataModel>>();

    }



    public async Task<APIPostDto> PostAPIUposts (APIPostDto newDto)
    {
        try
        {
            var res = await _http.PostAsJsonAsync("https://jsonplaceholder.typicode.com/posts",newDto);

                if (!res.IsSuccessStatusCode)
        {
            logger.LogWarning("POST failed. Status Code: {StatusCode}", 
                               res.StatusCode);
            return null;
        }
        return await res.Content.ReadFromJsonAsync<APIPostDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine("error: "+ex);
            return null;
        }



        
    }


}