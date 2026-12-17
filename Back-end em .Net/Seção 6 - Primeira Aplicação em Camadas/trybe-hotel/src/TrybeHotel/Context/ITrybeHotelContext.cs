using Microsoft.EntityFrameworkCore;


namespace TrybeHotel.Context
{
    public interface ITrybeHotelContext 
    {
        public int SaveChanges();
    }
}
