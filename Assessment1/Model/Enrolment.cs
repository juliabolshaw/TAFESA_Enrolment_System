using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assessment1.Model
{
    class Enrolment
    {
        // constants
        public const string DEF_GRADE = "No name provided";
        public const int DEF_SEM = 0;


        // variables
        private DateTime dateEnroled;
        private string grade;
        private int semester;
        private Subject subject;

        // assessor methods
        public DateTime EnrolmentDate { get; set; }

        public string EnrolmentGrade { get; set; }

        public int EnrolmentSem { get; set; }

        public Subject Subject { get; set; }

        // no-arg constructor
        public Enrolment() : this(DateTime.Today, DEF_GRADE, DEF_SEM, new Subject())
        { }

        // all-arg constructor
        public Enrolment(DateTime dateEnroled, string grade, int semester, Subject subject)
        {
            EnrolmentDate = dateEnroled;
            EnrolmentGrade = grade;
            EnrolmentSem = semester;
            Subject = subject;
        }

        public override string ToString()
        {
            return "Date Enroled: " + EnrolmentDate + ", Grade: " + EnrolmentGrade + ", Semester: " + EnrolmentSem + ", Subject: " + Subject;
        }

    }
}
