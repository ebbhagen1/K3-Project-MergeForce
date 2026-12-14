using System;
using System.Collections.Generic;
using System.Text;

namespace K3_Project
{
    public class Location
    {
        public int LocationId { get; }
        public string LocationName { get; }
        public string Details { get; }

        public Location(int locationId, string locationName, string details)
        {
            LocationId = locationId;
            LocationName = locationName;
            Details = details;
        }
    }
}
