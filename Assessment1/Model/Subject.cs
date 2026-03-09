using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assessment1.Model
{
    class Subject
    {
        // constants
        public const string DEF_SUB_CODE = "No code provided";
        public const string DEF_SUB_NAME = "No name provided";
        public const float DEF_COST = 0;


        // variables
        private string subjectCode;
        private string subjectName;
        private float cost;


        // assessor methods
        public string SubjectCode { get; set; }

        public string SubjectName { get; set; }

        public float SubjectCost { get; set; }


        // no-arg constructor
        public Subject() : this(DEF_SUB_CODE, DEF_SUB_NAME, DEF_COST)
        { }

        // all-arg constructor
        public Subject(string subjectCode, string subjectName, float cost)
        {
            SubjectCode = subjectCode;
            SubjectName = subjectName;
            SubjectCost = cost;
        }

        public override string ToString()
        {
            return "Subject Code: " + SubjectCode + ", Subject Name: " + SubjectName + ", Subject Cost: " + SubjectCost;
        }
    }
}
