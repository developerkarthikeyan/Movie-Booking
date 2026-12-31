using movie_booking.DTOs;

namespace movie_booking.Services.Interfaces
{
    public interface ILocationService
    {
        Task<List<LocationDto>> GetAllLocations();
    }
}
