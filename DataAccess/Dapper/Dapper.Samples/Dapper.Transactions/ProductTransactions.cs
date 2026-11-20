using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic;
using System.Collections;
using System.Threading.Channels;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Dapper.Transactions;

public class ProductTransactions
{
    public static async Task TransferStockAsync(SqliteConnection connection,
        int sourceProductId, int destinationProductId, int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero");
        if (sourceProductId == destinationProductId)
            throw new ArgumentException("Product source and destination ids must be different");

        using var transaction = connection.BeginTransaction();

        try
        {
            var decreaseStockQuery = "UPDATE Products SET Stock=Stock-$Quantity WHERE Id=$Id AND Stock>=$Quantity";
            var affectedRows = await connection.ExecuteAsync(
                decreaseStockQuery,
                new { Id = sourceProductId, Quantity = quantity },
                transaction
            );
            
            if (affectedRows != 1) throw new InvalidOperationException("Source Product could not be updated");

            var increaseStockQuery = "UPDATE Products SET Stock=Stock+$Quantity WHERE Id=$Id";
            affectedRows = await connection.ExecuteAsync(
                increaseStockQuery,
                new { Id = destinationProductId, Quantity = quantity },
                transaction
            );

            if (affectedRows != 1) throw new InvalidOperationException("Destination Product could not be updated");

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

}
