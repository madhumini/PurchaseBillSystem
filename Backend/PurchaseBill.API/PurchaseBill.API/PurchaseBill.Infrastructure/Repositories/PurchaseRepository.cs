using Dapper;
using Newtonsoft.Json;
using PurchaseBill.Application.DTOs;
using PurchaseBill.Application.Interfaces;
using PurchaseBill.Infrastructure;
using System.Data;

namespace PurchaseBill.Infrastructure.Repositories;

public class PurchaseRepository : IPurchaseRepository
{
    private readonly DbConnectionFactory _dbConnectionFactory;

    public PurchaseRepository(DbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<bool> AddPurchaseAsync(PurchaseRequest request)
    {
        using IDbConnection connection = _dbConnectionFactory.Create();

        var parameters = new DynamicParameters();

        parameters.Add("@Location_Id", request.Location_Id);

        parameters.Add("@Created_By", request.Created_By);

        parameters.Add(
            "@Items",
            JsonConvert.SerializeObject(request.Items)
        );


        await connection.ExecuteAsync(
            "SP_SavePurchaseBill",
            parameters,
            commandType: CommandType.StoredProcedure
        );


        return true;
    }
    public async Task<object> GetSummary()
    {


        using var connection =
        _dbConnectionFactory.Create();



        return await connection.QueryFirstAsync(

        "SP_GetPurchaseSummary",

        commandType:
        CommandType.StoredProcedure

        );


    }
}