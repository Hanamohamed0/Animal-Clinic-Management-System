using System.Collections.Generic;
using System;                           

namespace AnimalClinicManagement
{
    public class Pet
    {
        private int age;                

        public string Name { get; set; }       
        public string Gender { get; set; }
        public string Type { get; set; }
        public string Service { get; set; }
        public Owner Owner { get; set; }

        public int Age                           
        {
            get { return age; }
            set
            {
                if (value <= 0 || value > 100)
                    throw new ArgumentException("Age must be between 1 and 100.");
                age = value;
            }
        }

        public Pet(Owner owner, string name, int age, string gender, string type, string service)   
        {
            Owner = owner;
            Name = name;
            Age = age;
            Gender = gender;
            Type = type;
            Service = service;
        }

        public decimal Total => PriceList.Calculate(Service, Type);  
    }
}