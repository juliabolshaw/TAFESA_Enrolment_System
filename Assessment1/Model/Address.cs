using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assessment1.Model
{
    class Address
    {
        // constants
        public const int DEF_STREET_NUM = 0;
        public const string DEF_STREET_NAME = "No Name provided";
        public const string DEF_SUBURB = "No suburb provided";
        public const string DEF_POSTCODE = "No postcode provided";
        public const string DEF_STATE = "No state provided";


        // variables
        private int streetNum;
        private string streetName;
        private string suburb;
        private string postcode;
        private string state;


        // assessor methods
        public int AddressNum { get; set; }

        public string AddressName { get; set; }

        public string AddressSuburb { get; set; }

        public string AddressPostcode { get; set; }

        public string AddressState { get; set; }


        // no-arg constructor
        public Address() : this(DEF_STREET_NUM, DEF_STREET_NAME, DEF_SUBURB, DEF_POSTCODE, DEF_STATE) 
        { }

        // all-arg constructor
        public Address(int streetNum, string streetName, string suburb, string postcode, string state) 
        {
            AddressNum = streetNum;
            AddressName = streetName;
            AddressSuburb = suburb;
            AddressPostcode = postcode;
            AddressState = state;
        }

        public override string ToString()
        {
            return "Street Number: " + AddressNum + ", Street Name: " + AddressName +
                ", Suburb: " + AddressSuburb + ", Postcode: " + AddressPostcode + ", State: " + AddressState;
        }

    }
}
