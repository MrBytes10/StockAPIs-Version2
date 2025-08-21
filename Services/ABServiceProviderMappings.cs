using CsvHelper.Configuration;
using MyStockAPIs.Models;

namespace MyStockAPIs.Services
{
    public sealed class ABServiceProviderMappings: ClassMap<ABServiceProvider>
    {
        public ABServiceProviderMappings()
        {
            Map(m => m.Name).Name("Facility_N", "Name");
            Map(m => m.FacilityType).Name("Type", "FacilityType");
            Map(m => m.County).Name("County");
            Map(m => m.SubCounty).Name("Sub_County");
            Map(m => m.OperationalStatus).Name("OperationalStatus");
            Map(m => m.Latitude).Name("Latitude");
            Map(m => m.Longitude).Name("Longitude");
            Map(m => m.Email).Name("Email");
            Map(m => m.Phone).Name("Phone");
            Map(m => m.Address).Name("Address");
            Map(m => m.Website).Name("Website");
            Map(m => m.Description).Name("Description");
        }
    }
}
