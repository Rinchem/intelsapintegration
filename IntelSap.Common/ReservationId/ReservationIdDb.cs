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
    /// When 3B12R runs, it will store reservation id onto records with a matching order #.
    /// There should always be a matching order #, and only 1 record should return.
    /// An exception notification will be thrown when an attempt to add a reservationId
    /// to a record with an already existing Id is encountered.
    /// </summary>>
    public void StoreReservationId(string orderNumber, string reservationId)
    {
        try
        {
            Log.Debug("Storing reservation #.");
            // Grab records.
            var matchingRecords = FindMatchingRecord(orderNumber);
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

                        using var dbContext = new ReservationIdDbContext(_dbConnectionString);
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
    /// Used by the first-run 3B2 process to store the OrderNumber into the ReservationIdStorage DB.
    /// </summary>
    public void StoreOrderInfo(string orderName, string? groupCostCode)
    {
        // Order already exists -> crash.
        if (FindMatchingRecord(orderName).Any())
        {
            throw new ChemStarTechnicalException("Error. Order name already exists in ReservationId database.");
        }

        try
        {
            // No order found -> create new record.
            var record = CreateRecordWithoutReservation(orderName, groupCostCode);
            using var dbContext = new ReservationIdDbContext(_dbConnectionString);
            dbContext.ReservationIdStorages.Add(record);
            dbContext.SaveChanges();
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Error. Failed to store order info into ReservationId database.", e);
        }

    }

    private List<ReservationIdStorage> FindMatchingRecord(string orderNumber)
    {
        using var dbContext = new ReservationIdDbContext(_dbConnectionString);

        var existingOrders = dbContext.ReservationIdStorages
            .Where(record => record.OrderName.Equals(orderNumber))
            .ToList();

        return existingOrders;
    }

    /// <summary>
    ///  Build a record entry to store into the local db.
    /// </summary>
    /// <returns></returns>
    private ReservationIdStorage CreateRecordWithoutReservation(string orderName, string? groupCostCode)
    {
        return new ReservationIdStorage
        {
            OrderName = orderName,
            ReservationNumber = "",
            CostCode = groupCostCode,
            CreatedAtUtc = DateTime.Now
        };
    }

    /// <summary>
    /// Used in the last 3B2 run, records will be retrieved to send a 3B2 with an attached Reservation number.
    /// </summary>
    /// <param name="orderNumber"></param>
    /// <returns></returns>
    public string RetrieveReservationId(string orderNumber)
    {
        try
        {
            using var dbContext = new ReservationIdDbContext(_dbConnectionString);

            // Find record with matching Order and Reservation otherwise throw an exception.
            var record = dbContext.ReservationIdStorages
                .Where(record => record.OrderName.Equals(orderNumber) &&
                                 !string.IsNullOrEmpty(record.ReservationNumber))
                .ToList().First();

            return record.ReservationNumber;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Error. Order number with matching ReservationId does not exist in ReservationId database.", e);
        }
    }
}