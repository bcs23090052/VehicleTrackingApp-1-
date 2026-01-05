using SQLite;
using VehicleTrackingApp.Models;

namespace VehicleTrackingApp.Services;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _database;

    public DatabaseService(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<TripRecord>().Wait();
    }

    public Task<int> SaveTripAsync(TripRecord record)
    {
        return _database.InsertAsync(record);
    }

    public Task<int> DeleteTripAsync(TripRecord record)
    {
        return _database.DeleteAsync(record);
    }

}
