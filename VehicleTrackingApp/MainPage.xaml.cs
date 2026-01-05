using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Networking;
using VehicleTrackingApp.Models;
using VehicleTrackingApp.Services;
using System.IO;

namespace VehicleTrackingApp;

public partial class MainPage : ContentPage
{
    private DatabaseService _database;
    private TripRecord _lastSavedTrip;

    public MainPage()
    {
        InitializeComponent();

        string dbPath = Path.Combine(
            FileSystem.AppDataDirectory, "trip.db");

        _database = new DatabaseService(dbPath);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        VehicleIdLabel.Text = "VH-2026";
        VehicleStatusLabel.Text = "Active";
        LastUpdatedLabel.Text =
            $"Last updated: {DateTime.Now: dd MMM yyyy, HH:mm:ss}";

        LoadNetworkStatus();

        try
        {
            var permission =
                await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (permission != PermissionStatus.Granted)
            {
                LatitudeLabel.Text = "Permission denied";
                LongitudeLabel.Text = "Permission denied";
                return;
            }

            var location = await Geolocation.GetLocationAsync(
                new GeolocationRequest(GeolocationAccuracy.Medium));

            if (location != null)
            {
                LatitudeLabel.Text = location.Latitude.ToString("F6");
                LongitudeLabel.Text = location.Longitude.ToString("F6");
            }
        }
        catch
        {
            LatitudeLabel.Text = "Error";
            LongitudeLabel.Text = "Error";
        }
    }

    private void LoadNetworkStatus()
    {
        NetworkLabel.Text =
            Connectivity.Current.NetworkAccess == NetworkAccess.Internet
            ? "Connected"
            : "Disconnected";
    }

    // ================= SAVE TRIP =================
    private async void OnSaveTripClicked(object sender, EventArgs e)
    {
        TripIdErrorLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(TripIdEntry.Text) ||
            TripIdEntry.Text.Length < 3)
        {
            TripIdErrorLabel.Text =
                "Trip ID must be at least 3 characters.";
            TripIdErrorLabel.IsVisible = true;
            return;
        }

        var record = new TripRecord
        {
            TripId = TripIdEntry.Text,
            Location = $"{LatitudeLabel.Text}, {LongitudeLabel.Text}"
        };

        await _database.SaveTripAsync(record);

        _lastSavedTrip = record;

        SavedTripLabel.Text =
            $"Trip ID: {record.TripId}\n" +
            $"Latitude: {LatitudeLabel.Text}\n" +
            $"Longitude: {LongitudeLabel.Text}";
    }

    // ================= DELETE TRIP =================
    private async void OnDeleteTripClicked(object sender, EventArgs e)
    {
        if (_lastSavedTrip == null)
            return;

        await _database.DeleteTripAsync(_lastSavedTrip);

        _lastSavedTrip = null;
        SavedTripLabel.Text = "No trip saved yet.";
    }
}
