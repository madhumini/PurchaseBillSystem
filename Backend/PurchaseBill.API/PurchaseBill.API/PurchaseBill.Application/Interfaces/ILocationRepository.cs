using PurchaseBill.Domain.Entities;

public interface ILocationRepository
{

    Task<List<Location>> GetLocations();

}