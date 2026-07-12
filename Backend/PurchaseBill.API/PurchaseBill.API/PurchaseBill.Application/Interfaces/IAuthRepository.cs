using PurchaseBill.Application.DTOs;
using PurchaseBill.Domain;

namespace PurchaseBill.Application.Interfaces;

public interface IAuthRepository
{
  
    Task<LoginResponse> Login(LoginRequest request);

}
