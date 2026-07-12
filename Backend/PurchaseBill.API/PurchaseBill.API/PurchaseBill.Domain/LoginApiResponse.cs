using Newtonsoft.Json;

namespace PurchaseBill.Application;

public class LoginApiResponse
{
    [JsonProperty("User_Locations")]
    public List<Location> User_Locations { get; set; } = new();
}