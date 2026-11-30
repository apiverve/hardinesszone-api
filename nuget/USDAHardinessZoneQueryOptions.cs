using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.USDAHardinessZone
{
    /// <summary>
    /// Query options for the USDA Hardiness Zone API
    /// </summary>
    public class USDAHardinessZoneQueryOptions
    {
        /// <summary>
        /// The US ZIP code to get the USDA Plant Hardiness Zone for. ZIP+4 (97201-1234) and ZIPs missing their leading zero (2134) are accepted
        /// </summary>
        [JsonProperty("zip")]
        public string Zip { get; set; }
    }
}
