using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Assessment1.Model
{
    class Student: Person
    {
        // constants
        public const int DEF_STUDENT_ID = 0;
        public const string DEF_PROGRAM = "No Program provided";
        

        // variables
        private int studentID;
        private string program;
        private DateTime dateRegistered;
        private Enrolment enrolment;
       


        // assessor methods
        public int StudentID { get; set; }

        public string StudentProgram { get; set; }

        public DateTime StudentRegDate { get; set; }

        public Enrolment Enrolment { get; set; }

     

        // no-arg constructor
        public Student() : this(DEF_STUDENT_ID, DEF_PROGRAM, DateTime.Today, new Enrolment(), "No name provided", "No email provided", "No phone number provided", new Address())
        { }

        public Student(int studentID)
        {
            StudentID = studentID;
        }

        // all-arg constructor
        public Student(int studentID, string program, DateTime dateRegistered, Enrolment enrolment, string name, string email, string phoneNumber, Address address) : base(name, email, phoneNumber, address)
        {
            StudentID = studentID;
            StudentProgram = program;
            StudentRegDate = dateRegistered;
            Enrolment = enrolment;
        }

        public override string ToString()
        {
            return base.ToString() + "Student ID: " + StudentID + ", Program: " + StudentProgram + ", Date Registered: " + StudentRegDate + ", Enrolment Info: " + Enrolment;
        }
    }
}
