using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assessment1.Model
{
    class Person
    {
        // constants
        public const string DEF_NAME = "No Name provided";
        public const string DEF_EMAIL = "No email provided";
        public const string DEF_PHONE_NUMBER = "No phone number provided";


        // variables
        private string name;
        private string email;
        private string phoneNumber;
        private Address address;


        // assessor methods
        public string PersonName { get; set; }

        public string PersonEmail { get; set; }

        public string PersonNum { get; set; }

        public Address Address { get; set; }

        // no-arg constructor
        public Person() : this(DEF_NAME, DEF_EMAIL, DEF_PHONE_NUMBER, new Address())
        { }

        // all-arg constructor
        public Person(string name, string email, string phoneNumber, Address address)
        { 
            PersonName = name;
            PersonEmail = email;
            PersonNum = phoneNumber;
            Address = address;

        }

        public override string ToString()
        {
            return "Name: " + PersonName + ", Email: " + PersonEmail + ", Phone Number: " + PersonNum + ", Address: " + Address;
        }
    }
}
