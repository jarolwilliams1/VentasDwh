using System;

namespace VentasDwh.Api.model
{
    public sealed class Customers
    {
        public int CustomerID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int CityID { get; set; }
    }
}
