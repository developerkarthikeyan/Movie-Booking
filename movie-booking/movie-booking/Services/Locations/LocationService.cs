using Microsoft.EntityFrameworkCore;
using movie_booking.Data;
using movie_booking.DTOs;
using movie_booking.Services.Interfaces;

namespace movie_booking.Services
{
    public class LocationService : ILocationService
    {
        private readonly AppDbContex db;

        public LocationService(AppDbContex db)
        {
            this.db = db;
        }

        public async Task<List<LocationDto>> GetAllLocations()
        {
            return await db.Locations
                .OrderBy(l => l.LocationName)
                .Select(l => new LocationDto
                {
                    LocationId = l.LocationId,
                    LocationName = l.LocationName
                })
                .ToListAsync();
        }
    }
}
