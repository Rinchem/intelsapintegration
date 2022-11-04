using ChemStarCommon.Exceptions;
using IntelSap.Common.ReservationId.Models;
using Serilog;

namespace IntelSap.Common.ReservationId;

public class ReservationIdDb : IReservationIdDb
{
    private readonly string _dbConnectionString;

    public ReservationIdDb(string dbConnectionString)
    {
        _dbConnectionString = dbConnectionString;
    }

    /// <summary>
    ///     When 3B12R runs, it will store reservation id onto records with a matching order #.
    ///     There should always be a matching order #, and only 1 record should return.
    ///     An exception notification will be thrown when an attempt to add a reservationId
    ///     to a record with an already existing Id is encountered.
    /// </summary>
    /// >
    public void StoreReservationId(int recordId, string reservationId)
    {
        try
        {
            Log.Debug("Storing reservation #.");

            // Grab record.
            using var dbContext = new ReservationIdDbContext(_dbConnectionString);
            var matchingRecords = dbContext.ReservationIdStorages
                .Where(record => record.Id == recordId)
                .ToList();

            // No orders exist -> throw exception and notify.
            if (!matchingRecords.Any())
            {
                throw new ChemStarTechnicalException(
                    "Error. Order number does not exist in ReservationId database.");
            }

            switch (matchingRecords.Count)
            {
                // Multiple Orders exist -> throw exception and notify.
                case > 2:
                    throw new ChemStarTechnicalException(
                        "Error. Order number found on multiple records in ReservationId database.");
                // Single order exists -> Update to add ReservationId.
                case 1:
                    {
                        // reservationId already exists -> throw exception and notify, don't overwrite.
                        if (!string.IsNullOrEmpty(matchingRecords.First().ReservationNumber))
                            throw new ChemStarTechnicalException(
                                "Error. ReservationId already exists for this record.");

                        matchingRecords.First().ReservationNumber = reservationId;
                        dbContext.Update(matchingRecords.First());
                        dbContext.SaveChanges();
                        break;
                    }
            }
        }
        catch (ChemStarTechnicalException)
        {
            throw;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to save ReservationId into the ReservationId database.", e);
        }
    }

    /// <summary>
    ///     Used by the first-run 3B2 process to store the OrderNumber into the ReservationIdStorage DB.
    /// </summary>
    public ReservationIdStorage StoreOrderInfo(string orderName, string? groupCostCode)
    {
        try
        {
            // No order found -> create new record.
            var record = CreateRecordWithoutReservation(orderName, groupCostCode);
            using var dbContext = new ReservationIdDbContext(_dbConnectionString);
            dbContext.ReservationIdStorages.Add(record);
            dbContext.SaveChanges();
            return record;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Error. Failed to store order info into ReservationId database.", e);
        }
    }

    public List<ReservationIdStorage> FindMatchingRecords(string orderName, string groupCode)
    {
        using var dbContext = new ReservationIdDbContext(_dbConnectionString);

        var existingOrders = dbContext.ReservationIdStorages
            .Where(record => record.OrderName.Equals(orderName) && record.CostCode == groupCode)
            .ToList();

        return existingOrders;
    }

    public List<ReservationIdStorage> FindMatchingRecords(string orderName)
    {
        using var dbContext = new ReservationIdDbContext(_dbConnectionString);

        var existingOrders = dbContext.ReservationIdStorages
            .Where(record => record.OrderName.Equals(orderName))
            .ToList();

        return existingOrders;
    }

    /// <summary>
    ///     Build a record entry to store into the local db.
    /// </summary>
    /// <returns></returns>
    private ReservationIdStorage CreateRecordWithoutReservation(string orderName, string? groupCostCode)
    {
        return new ReservationIdStorage
        {
            OrderName = orderName,
            ReservationNumber = "",
            CostCode = groupCostCode
        };
    }

    public void MarkOrderAsProcessed(string orderName, string processed)
    {
        using var dbContext = new ReservationIdDbContext(_dbConnectionString);
        // Grab record.
        var matchingRecords = FindMatchingRecords(orderName);
        matchingRecords.ForEach(matchingRecord =>
        {
            matchingRecord.OrderStatus = "Processed";
            dbContext.ReservationIdStorages.Update(matchingRecord);
        });

        dbContext.SaveChanges();
    }

    public bool HasOrderBeenProcessed(string orderName)
    {
        using var dbContext = new ReservationIdDbContext(_dbConnectionString);
        var matchingRecord = dbContext.ReservationIdStorages
            .Where(record => orderName == record.OrderName)
            .ToList()
            .First();

        return matchingRecord.OrderStatus == "Processed";
    }
}