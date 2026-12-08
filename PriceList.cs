using System;
using System.Collections.Generic;
using System.Text;
namespace AnimalClinicManagement
{
    public static class PriceList
    {

        public static readonly Dictionary<string, decimal> Services =
            new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            { "Checkup", 100 },
            { "Grooming", 150 },
            { "Vaccination", 200 },
            { "Treatment", 180 },
            { "Other", 100 }
        };

        public static readonly Dictionary<string, decimal> TypeFees =
            new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            { "Cat", 10 },
            { "Dog", 20 },
            { "Bird", 5 },
            { "Rabbit", 5 },
            { "Fish", 5 },
            { "Other", 10 }
        };

        public static decimal Calculate(string service, string type)
        {
            decimal servicePrice = 0;
            decimal typeFee = 0;

            Services.TryGetValue(service.Trim(), out servicePrice);
            TypeFees.TryGetValue(type.Trim(), out typeFee);

            return servicePrice + typeFee;
        }
    }
}