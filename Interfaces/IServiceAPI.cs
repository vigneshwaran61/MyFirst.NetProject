using System.Reflection.Metadata.Ecma335;
using wahab.models;

public interface IServiceAPI
{
    public   Task<List<APIGetDataModel>> API1();

    public Task<APIPostDto> PostAPIUposts( APIPostDto newDto);
}