using DashboardData.Data;
using DashboardData.Models;
using Microsoft.EntityFrameworkCore;

namespace DashboardData.Services
{
    public class SensorService : ISensorService
    {
        private readonly AppDbContext _dbContext;

        public SensorService(AppDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<List<SensorData>> GetSensorsAsync()
        {
            return await _dbContext.Sensors
                .Include(s => s.Location)
                .ToListAsync();
        }

        public async Task<List<Location>> GetLocationsAsync()
        {
            return await _dbContext.Locations.ToListAsync();
        }

        public async Task<SensorData?> GetSensorByIdAsync(int id)
        {
            return await _dbContext.Sensors.FindAsync(id);
        }

        public async Task AddSensorAsync(SensorData sensor)
        {
            sensor.LastUpdate = DateTime.Now;
            sensor.Values.Add(new SensorValueHistory {
                MeasuredValue = sensor.Value,
                Date = DateTime.Now
            });
            await _dbContext.Sensors.AddAsync(sensor);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateSensorAsync(SensorData sensor)
        {
            sensor.LastUpdate = DateTime.Now;
            sensor.Values.Add(new SensorValueHistory {
                MeasuredValue = sensor.Value,
                Date = DateTime.Now
            });
            _dbContext.Sensors.Update(sensor);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteSensorAsync(int id)
        {
            var sensor = await _dbContext.Sensors.FindAsync(id);
            if (sensor != null)
            {
                _dbContext.Sensors.Remove(sensor);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<List<SensorData>> GetCriticalSensorsAsync(double threshold)
        {
            return await _dbContext.Sensors
                .Include(s => s.Location)
                .Where(s => s.Value > threshold)
                .OrderByDescending(s => s.Value)
                .ToListAsync();
        }

        public async Task<double> GetAverageValueAsync()
        {
            if (!await _dbContext.Sensors.AnyAsync()) return 0;
            return await _dbContext.Sensors.AverageAsync(s => s.Value);
        }

        public async Task<double> GetMaxValueAsync()
        {
            if (!await _dbContext.Sensors.AnyAsync()) return 0;
            return await _dbContext.Sensors.MaxAsync(s => s.Value);
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _dbContext.Sensors.CountAsync();
        }

        public async Task<List<LocationStat>> GetAverageValueByLocationAsync()
        {
            return await _dbContext.Sensors
                .Include(s => s.Location)
                .GroupBy(s => s.Location.Name)
                .Select(g => new LocationStat
                {
                    LocationName = g.Key ?? "Inconnu",
                    AverageValue = g.Average(s => s.Value)
                })
                .ToListAsync();
        }

        public async Task<List<LocationCountStat>> GetSensorCountByLocationAsync()
        {
            return await _dbContext.Sensors
                .Include(s => s.Location)
                .GroupBy(s => s.Location.Name)
                .Select(g => new LocationCountStat
                {
                    LocationName = g.Key ?? "Inconnu",
                    Count = g.Count()
                })
                .ToListAsync();
        }

        public async Task<List<SensorData>> SearchSensorsAsync(string? locationName, string? searchText, bool criticalOnly = false)
        {
            IQueryable<SensorData> query = _dbContext.Sensors.Include(s => s.Location).AsQueryable();

            if (!string.IsNullOrEmpty(locationName))
                query = query.Where(s => s.Location.Name == locationName);

            if (!string.IsNullOrEmpty(searchText))
                query = query.Where(s => s.Name.Contains(searchText));

            if (criticalOnly)
                query = query.Where(s => s.Value > 30.0);

            return await query.ToListAsync();
        }
    }
}