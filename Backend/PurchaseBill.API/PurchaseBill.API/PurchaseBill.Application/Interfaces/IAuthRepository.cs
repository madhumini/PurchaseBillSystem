public interface IAuthService
{

    Task<LoginResponseDto> Login(
    LoginRequestDto request
    );

}