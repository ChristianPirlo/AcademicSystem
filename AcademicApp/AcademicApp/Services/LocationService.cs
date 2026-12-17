using AcademicApp.Shared.Services;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;

namespace AcademicApp.Services;

public class LocationService : ILocationService
{
    public async Task<LocationData?> GetCurrentLocationAsync()
    {
        try
        {
            var permission = await Permissions.CheckStatusAsync<
                Permissions.LocationWhenInUse>();

            if (permission != PermissionStatus.Granted)
            {
                permission = await Permissions.RequestAsync<
                    Permissions.LocationWhenInUse>();
            }

            if (permission != PermissionStatus.Granted)
                throw new Exception("Izin lokasi tidak diberikan.");

            var request = new GeolocationRequest(
                GeolocationAccuracy.Medium,
                TimeSpan.FromSeconds(10));

            var location = await Geolocation.Default
                .GetLocationAsync(request);

            if (location == null)
                throw new Exception("Lokasi GPS tidak ditemukan.");

            return new LocationData
            {
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Accuracy = location.Accuracy ?? 0
            };
        }
        catch (FeatureNotEnabledException)
        {
            throw new Exception("GPS perangkat belum aktif.");
        }
        catch (PermissionException)
        {
            throw new Exception("Izin lokasi tidak diberikan.");
        }
        catch (Exception ex)
        {
            throw new Exception("Gagal mengambil lokasi: " + ex.Message);
        }
    }
}
