using PurchaseBill.Application.Interfaces;
using System.Net.Http;
using Microsoft.Extensions.Http;
using Dapper;
using PurchaseBill.Domain;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using PurchaseBill.API.Services;
using System.Data;
using System.Text;
using PurchaseBill.Application;

namespace Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly DbConnectionFactory _factory;
        private readonly HttpClient _client;
        private readonly JwtService _jwt;

        public AuthRepository(
            DbConnectionFactory factory,
            IHttpClientFactory httpClientFactory,
            JwtService jwt)
        {
            _factory = factory;
            // Create a named client 'Auth' (configured in Program.cs)
            _client = httpClientFactory.CreateClient("Auth");
            _jwt = jwt;
        }

        private async Task SaveUserLocationsAsync(
          List<Location> locations)
        {
            using var connection = _factory.Create();

            var json = JsonConvert.SerializeObject(
                new
                {
                    User_Locations = locations
                });


            await connection.ExecuteAsync(
                "SP_SaveLocations",
                new
                {
                    Data = json
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<LoginResponse> Login(LoginRequest request)
        {
            try
            {
                var json = JsonConvert.SerializeObject(request);

                var response = await _client.PostAsync(
                    "https://ez-staging-api.azurewebsites.net/api/External_Api/POS_Api/Invoke",
                    new StringContent(json, Encoding.UTF8, "application/json"));


                if (!response.IsSuccessStatusCode)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Invalid login"
                    };
                }


                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine(content);

                var apiResult =
                    JsonConvert.DeserializeObject<LoginApiResponse>(content);


                if (apiResult == null)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Invalid response from login API"
                    };
                }


                if (apiResult.User_Locations.Any())
                {
                    await SaveUserLocationsAsync(
                        apiResult.User_Locations
                    );
                }


                return new LoginResponse
                {
                    Success = true,

                    Token = _jwt.GenerateToken(
                        request.API_Body.Username
                    ),

                    Locations = apiResult.User_Locations,

                    Message = "Login successful"
                };
            }
            catch (Exception ex)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

   
    }
    }