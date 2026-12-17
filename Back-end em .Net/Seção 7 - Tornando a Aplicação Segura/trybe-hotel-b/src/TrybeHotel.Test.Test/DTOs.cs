
namespace trybe_hotel.Test.Test;
public class LoginJson {
    public string? token { get; set; }
}

public class UserPostJson {
        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? UserType { get; set; }
}

public class ErrorJson {
    public string? message { get; set; }
}

public class HotelPostJson {
        public int HotelId { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public int CityId { get; set; }
        public string? CityName { get; set; }
}


public class HotelJson {
        public int HotelId { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public int CityId { get; set; }
        public string? CityName { get; set; }
}


public class RoomPostJson {
        public int RoomId { get; set; }
        public string? Name { get; set; }
        public int Capacity { get; set; }
        public string? Image { get; set; }
        public HotelJson? Hotel { get; set; }
}

public class BookingPostJson
{
    public int BookingId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public int GuestQuant { get; set; }
    public RoomPostJson? Room { get; set; }
}