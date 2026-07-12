using Dapper;
using System.Data;

public class LocationRepository
       
{

    private readonly DbConnectionFactory factory;


    public LocationRepository(
    DbConnectionFactory factory)
    {
        this.factory = factory;
    }



    public async Task<List<LocationDto>> GetLocations(
    int userId)
    {


        using var con = factory.Create();


        return (
        await con.QueryAsync<LocationDto>(

        "SP_GetUserLocations",

        new
        {
            UserId = userId
        },

        commandType:
        CommandType.StoredProcedure

        )
        ).ToList();


    }


}