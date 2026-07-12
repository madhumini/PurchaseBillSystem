using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;


namespace PurchaseBill.API.Services
{
    public class JwtService
    {

        private readonly IConfiguration _config;


        public JwtService(IConfiguration config)
        {
            _config = config;
        }



        public string GenerateToken(string email)
        {

            var key =
            new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
            _config["Jwt:Key"]));


            var credentials =
            new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);



            var token =
            new JwtSecurityToken(

                issuer: _config["Jwt:Issuer"],

                audience: _config["Jwt:Audience"],

                claims: null,

                expires:
                DateTime.Now.AddHours(2),

                signingCredentials:
                credentials
            );


            return new JwtSecurityTokenHandler()
            .WriteToken(token);

        }

    }
}