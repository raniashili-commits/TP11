using System.ComponentModel.DataAnnotations;

namespace DashboardData.Models
{
    public class SensorValueHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public double MeasuredValue { get; set; }

        // Changement de 'Timestamp' vers 'Date' pour correspondre au Service
        public DateTime Date { get; set; } = DateTime.Now;

        //===== Entity Framework Core relationships ======
        public int SensorDataId { get; set; }  
        public SensorData SensorData { get; set; } 
    }
}