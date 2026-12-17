namespace AcademicApp.Shared.Services;

public interface ILocationService
{
    Task<LocationData?> GetCurrentLocationAsync();
}

public class LocationData
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double Accuracy { get; set; }
}
