using System.Globalization;
using Sem2_Neupauer.Models;

namespace Sem2_Neupauer.UIModels
{
    public class POIUI
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string CreatedAt { get; set; }
        public string UpdatedAt { get; set; }

        public POIUI(POI poi)
        {
            Id = poi.Id;
            Name = poi.Name;
            Description = poi.Description;
            Latitude = poi.Position.Latitude.ToString("F5", CultureInfo.InvariantCulture);
            Longitude = poi.Position.Longitude.ToString("F5", CultureInfo.InvariantCulture);
            CreatedAt = DateTimeOffset.FromUnixTimeMilliseconds(poi.CreatedAt).ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss");
            if (poi.UpdatedAt == 0)
            {
                UpdatedAt = "";
            }
            else
            {
                UpdatedAt = DateTimeOffset.FromUnixTimeMilliseconds(poi.UpdatedAt).ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss");
            }
        }
    }
}
