using SQLite;

namespace VehicleTrackingApp.Models;

public class TripRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string TripId { get; set; }

    public string Location { get; set; }
}
