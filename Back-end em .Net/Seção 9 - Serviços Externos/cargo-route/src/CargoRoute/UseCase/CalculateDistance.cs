using CargoRoute.DTOs;

namespace CargoRoute.UseCase;

public class CalculateDistance : ICalculateDistance
{

    private readonly HttpClient _client;
    public CalculateDistance(HttpClient client)
    {
        _client = client;
    }

    public async Task<DistanceResponse> Execute(DistanceRequest distanceRequest)
    {
        throw new NotImplementedException();
    }

     private int CalculateDistanceFromCoordinates (string latitudeOrigin, string longitudeOrigin, string latitudeDestiny, string longitudeDestiny) {
        double latOrigin = double.Parse(latitudeOrigin.Replace('.',','));
        double lonOrigin = double.Parse(longitudeOrigin.Replace('.',','));
        double latDestiny = double.Parse(latitudeDestiny.Replace('.',','));
        double lonDestiny = double.Parse(longitudeDestiny.Replace('.',','));
        double R = 6371;
        double dLat = radiano(latDestiny - latOrigin);
        double dLon = radiano(lonDestiny - lonOrigin);
        double a = Math.Sin(dLat/2) * Math.Sin(dLat/2) + Math.Cos(radiano(latOrigin)) * Math.Cos(radiano(latDestiny)) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1-a));
        double distance = R * c;
        return int.Parse(Math.Round(distance,0).ToString());
    }

    private double radiano(double degree) {
        return degree * Math.PI / 180;
    }
}