public class AuthService : IAuthService
{

    private readonly IAuthRepository repository;


    public AuthService(
    IAuthRepository repository)
    {
        this.repository = repository;
    }



    public async Task<LoginResponseDto> Login(
    LoginRequestDto request)
    {


        // call external API here


        var locations = new List<LocationDto>();


        var userId =
        await repository.SaveLocations(
        request.Email,
        locations
        );



        return new LoginResponseDto
        {

            Success = true,

            UserId = userId,

            Locations = locations

        };


    }


}