public class LoginResponse
{

    public bool Success { get; set; }

    public string Token { get; set; }
    public string Message { get; set; }

    public int UserId { get; set; }

    public object Locations { get; set; }

}