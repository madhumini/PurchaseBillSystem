using Newtonsoft.Json;

namespace PurchaseBill.Domain;

public class LoginRequest
{
    [JsonProperty("Api_Action")]
    public string API_Action { get; set; } = string.Empty;

    [JsonProperty("Device_Id")]
    public string Device_Id { get; set; } = string.Empty;
    [JsonProperty("Sync_Time")]
    public string Sync_Time { get; set; } = string.Empty;
    [JsonProperty("Company_Code")]
    public string Company_Code { get; set; } = string.Empty;

    [JsonProperty("Api_Body")]
    public LoginBody API_Body { get; set; } = new();
}