using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HikeManagmentApp
{
    [SQLite.Table("Hike")]
    public class Hike
    {
        [PrimaryKey, AutoIncrement]
        public int HikeId { get; set; }
        public string HikeName { get; set; }
        public string Location { get; set; }
        public DateTime? DoH { get; set; }
        public bool Parking { get; set; }
        public string Length { get; set; }
        public string Difficulty { get; set; }
        public string Description { get; set; }
        public Hike() { }

        public Hike(int hikeId, string hikeName, string location, DateTime? doH,
            bool parking, string length, string difficulty, string description)
        {
            HikeId = hikeId;
            HikeName = hikeName;
            Location = location;
            DoH = doH;
            Parking = parking;
            Length = length;
            Difficulty = difficulty;
            Description = description;
        }

    }
}
