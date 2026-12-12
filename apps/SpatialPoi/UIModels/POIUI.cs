using Sem1_Neupauer.Models;
using System;

namespace Sem1_Neupauer.UIModels
{
    public class POIUI
    {
        public POIUI(POI poi)
        {
            Id = poi.Id.ToString();
            Name = poi.Name;
            Description = poi.Description;
            Address = poi.Address;
            Latitude = poi.Position.Latitude.ToString("F6");
            Longitude = poi.Position.Longitude.ToString("F6");
            CreatedAt = DateTimeOffset.FromUnixTimeMilliseconds(poi.CreatedAt).ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss");
            if (poi.UpdatedAt == 0)
            {
                UpdatedAt = string.Empty;
            }
            else
            {
                UpdatedAt = DateTimeOffset.FromUnixTimeMilliseconds(poi.UpdatedAt).ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss");
            }
        }

        public int RowNumber { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string CreatedAt { get; set; }
        public string UpdatedAt { get; set; }
    }
}
