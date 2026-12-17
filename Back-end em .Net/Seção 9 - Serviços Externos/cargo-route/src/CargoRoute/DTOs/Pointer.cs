namespace CargoRoute.DTOs;

public class Pointer
{
    public string? Cep { get; set; }
    public string? Number { get; set; }
}

public class PointerDistance : Pointer
{
    public int DistanceFromOrigin { get; set; }
    public int DistanceFromPreviousPoint { get; set; }
}