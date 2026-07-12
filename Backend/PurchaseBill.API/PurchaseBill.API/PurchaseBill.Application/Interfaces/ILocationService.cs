public interface ILocationService
{

    Task<List<LocationDto>> GetUserLocations(
    int userId
    );

}