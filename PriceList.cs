using System;
using System.Collections.Generic;
using System.Text;
namespace PetClinicApp
{
    public static class PriceList
    {
        public static readonly Dictionary<string, decimal> Services = new Dictionary<string, decimal>
        {
            { "Checkup", 100 },
            { "Grooming", 150 },
            { "Vaccination", 200 },
            { "Boarding", 250 }
        };

        public static readonly Dictionary<string, decimal> TypeFees = new Dictionary<string, decimal>
        {
            { "Cat", 10 },
            { "Dog", 20 },
            { "Bird", 5 },
            { "Rabbit", 5 }
        };

        public static decimal Calculate(string service, string type)
            => Services[service] + TypeFees[type];
    }
}