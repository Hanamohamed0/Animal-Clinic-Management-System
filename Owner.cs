using System;
using System.Collections.Generic;
using System.Text;

namespace AnimalClinicManagement
{
    public class Owner
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Pet { get; set; }
        public string Service { get; set; }

     
    public Owner(string name, string phone, string address, string pet, string service)
        {
            Name = name;
            Phone = phone;
            Address = address;
            Pet = pet;
            Service = service;
        }
} }
