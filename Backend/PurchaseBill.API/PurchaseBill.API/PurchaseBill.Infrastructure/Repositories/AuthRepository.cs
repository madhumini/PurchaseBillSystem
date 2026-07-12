
public class AuthRepository 
{

    private readonly DbConnectionFactory factory;


    public AuthRepository(
    DbConnectionFactory factory)
    {
        this.factory = factory;
    }



    public async Task<int> SaveLocations(
    string email,
    List<LocationDto> locations)
    {


        using var con = factory.Create();


        // Dapper SP call here


        return 1;

    }


}