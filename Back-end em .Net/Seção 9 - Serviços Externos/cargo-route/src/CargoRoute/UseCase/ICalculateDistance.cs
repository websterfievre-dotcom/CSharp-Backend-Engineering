using CargoRoute.DTOs;

namespace CargoRoute.UseCase;

public interface ICalculateDistance
{
    Task<DistanceResponse> Execute(DistanceRequest distanceRequest);
}