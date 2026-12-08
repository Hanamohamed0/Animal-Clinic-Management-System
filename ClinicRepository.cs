using System;
using System.Collections.Generic;
using System.Text;
namespace AnimalClinicManagement   
{
    public class ClinicRepository
    {
        private static ClinicRepository? instance;
        public static ClinicRepository Instance
        {
            get
            {
                if (instance == null) instance = new ClinicRepository();
                return instance;
            }
        }

        private readonly List<Owner> owners = new List<Owner>();

        public IReadOnlyList<Owner> Owners => owners;
        public Owner? CurrentOwner { get; private set; }
        public Pet? CurrentPet { get; set; }

        public void AddOwner(Owner owner)
        {
            owners.Add(owner);
            CurrentOwner = owner;
        }

        public void ResetSession()
        {
            CurrentOwner = null;
            CurrentPet = null;
        }
    }
}