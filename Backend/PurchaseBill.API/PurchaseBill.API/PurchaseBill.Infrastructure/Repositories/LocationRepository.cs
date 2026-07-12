using Dapper;
using System.Data;

public class LocationRepository: ILocationRepository

{

    private readonly DbConnectionFactory factory;


    public LocationRepository(
    DbConnectionFactory factory)
    {
        this.factory = factory;
    }



    public async Task<List<Location>> GetLocations(
    )
    {


        using var con = factory.Create();


        return (
        await con.QueryAsync<Location>(

        "SP_GetLocations",

        commandType:
        CommandType.StoredProcedure

        )
        ).ToList();


    }


}