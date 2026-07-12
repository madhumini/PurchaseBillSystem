using Dapper;
using PurchaseBill.Application.DTOs;
using PurchaseBill.Application.Interfaces;
using PurchaseBill.Infrastructure.Data;
using System.Data;

namespace PurchaseBill.Infrastructure.Repositories;

public class PurchaseRepository : IPurchaseRepository
{
    private readonly DbConnectionFactory _dbConnectionFactory;

    public PurchaseRepository(DbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<bool> AddPurchaseAsync(PurchaseRequestDto request)
    {
        using IDbConnection connection = _dbConnectionFactory.Create();

        var parameters = new DynamicParameters();

        parameters.Add("@Batch", request.Batch);
        parameters.Add("@TotalItems", request.Items.Count);

        // Add TVP or other parameters for purchase details here

        await connection.ExecuteAsync(
            "SP_SavePurchaseBill",
            parameters,
            commandType: CommandType.StoredProcedure);

        return true;
    }
}