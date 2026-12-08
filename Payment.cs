using System;
using System.Collections.Generic;
using System.Text;
namespace AnimalClinicManagement
{
    public class Payment
    {
        public Pet Pet { get; }
        public DateTime Date { get; }
        public decimal Total => Pet.Total;

        public string Summary =>
            $"{Pet.Owner.Name} | {Pet.Name} ({Pet.Type}) | {Pet.Service}";

        public Payment(Pet pet)
        {
            if (pet == null)
                throw new ArgumentNullException(nameof(pet));

            Pet = pet;
            Date = DateTime.Now;
        }
    }
}