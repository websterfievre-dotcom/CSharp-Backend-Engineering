namespace CargoRoute.DTOs;

public class DistanceRequest
{
    public Pointer? Origin { get; set; }
    public List<Pointer>? Destinations { get; set; }
}

public class DistanceResponse
{
    public Pointer? Origin { get; set; }
    public List<PointerDistance>? Destinations { get; set; }
}
