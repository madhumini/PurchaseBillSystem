public class LoginResponseDto
{

    public bool Success { get; set; }

    public string Token { get; set; }

    public int UserId { get; set; }

    public List<LocationDto> Locations { get; set; }

}