using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assessment1.Model;

namespace Assessment1
{
    class Program
    {
        static void Main(string[] args)
        {
            // --------------------------------------------------
            // Testing Address class
            // --------------------------------------------------

            Console.WriteLine("\n================= ADDRESS CLASS TEST =================\n");

            // Testing no-arg constructor
            Console.WriteLine("---- No-arg constructor test ----");

            Address a1 = new Address();
            Console.WriteLine("Address created with no-arg constructor:");
            Console.WriteLine(a1);
            Console.WriteLine();

            // Testing all-arg constructor
            Console.WriteLine("---- All-arg constructor test ----");

            Address a2 = new Address(120, "Grote St", "Adelaide", "5000", "SA");
            Console.WriteLine("Address created with all-arg constructor:");
            Console.WriteLine(a2);
            Console.WriteLine();

            // Testing assessor methods
            Console.WriteLine("---- Assessor methods test ----");

            Console.WriteLine("Before changes:");
            Console.WriteLine("Street Number: " + a2.AddressNum);
            Console.WriteLine("Street Name: " + a2.AddressName);
            Console.WriteLine("Suburb: " + a2.AddressSuburb);
            Console.WriteLine("Postcode: " + a2.AddressPostcode);
            Console.WriteLine("State: " + a2.AddressState);
            Console.WriteLine();

            // Change values
            a2.AddressNum = 32;
            a2.AddressName = "Angas St";
            a2.AddressSuburb = "Adelaide";
            a2.AddressPostcode = "5000";
            a2.AddressState = "SA";

            Console.WriteLine("After changes:");
            Console.WriteLine("Street Number: " + a2.AddressNum);
            Console.WriteLine("Street Name: " + a2.AddressName);
            Console.WriteLine("Suburb: " + a2.AddressSuburb);
            Console.WriteLine("Postcode: " + a2.AddressPostcode);
            Console.WriteLine("State: " + a2.AddressState);
            Console.WriteLine();

            // Testing to string
            Console.WriteLine("---- ToString() test ----");

            Console.WriteLine(a2);
            Console.WriteLine();
            
            Console.WriteLine("\n================= END TESTING =================");



            // --------------------------------------------------
            // Testing Person class
            // --------------------------------------------------
    
            Console.WriteLine("\n================= PERSON CLASS TEST =================\n");
            
            // Testing no-arg constructor
            Console.WriteLine("---- No-arg constructor test ----");

            Person p1 = new Person();
            Console.WriteLine("Person created with no-arg constructor:");
            Console.WriteLine(p1);
            Console.WriteLine();

            // Testing all-arg constructor
            Console.WriteLine("---- All-arg constructor test ----");

            Address addr = new Address(120, "Grote St", "Adelaide", "5000", "SA");
            Person p2 = new Person(
                "Julia",
                "juliasalles@gmail.com",
                "0412345678",
                addr
            );
            Console.WriteLine("Person created with all-arg constructor:");
            Console.WriteLine(p2);
            Console.WriteLine();

            // Testing assessor methods
            Console.WriteLine("---- Assessor methods test ----");

            Console.WriteLine("Before changes:");
            Console.WriteLine("Name: " + p2.PersonName);
            Console.WriteLine("Email: " + p2.PersonEmail);
            Console.WriteLine("Phone: " + p2.PersonNum);
            Console.WriteLine("Address: " + p2.Address);
            Console.WriteLine();


            // Change values 
            p2.PersonName = "Julia Salles";
            p2.PersonEmail = "julia.new@email.com";
            p2.PersonNum = "0499999999";
            p2.Address = new Address(32, "Angas St", "Adelaide", "5000", "SA");

            Console.WriteLine("After changes:");
            Console.WriteLine("Name: " + p2.PersonName);
            Console.WriteLine("Email: " + p2.PersonEmail);
            Console.WriteLine("Phone: " + p2.PersonNum);
            Console.WriteLine("Address: " + p2.Address);
            Console.WriteLine();

            // Testing ToString()
            Console.WriteLine("---- ToString() test ----");

            Console.WriteLine(p2);
            Console.WriteLine();



            // --------------------------------------------------
            // Testing Subject class
            // --------------------------------------------------

            Console.WriteLine("\n================= SUBJECT CLASS TEST =================\n");

            // Testing no-arg constructor
            Console.WriteLine("---- No-arg constructor test ----");

            Subject sub1 = new Subject();
            Console.WriteLine("Subject created with no-arg constructor:");
            Console.WriteLine(sub1);
            Console.WriteLine();

            // Testing all-arg constructor
            Console.WriteLine("---- All-arg constructor test ----");

            Subject sub2 = new Subject(
                "ICT50220",
                "Diploma of Information Technology",
                8500f
            );

            Console.WriteLine("Subject created with all-arg constructor:");
            Console.WriteLine(sub2);
            Console.WriteLine();

            // Testing assessor methods        
            Console.WriteLine("---- Assessor methods test ----");

            Console.WriteLine("Before changes:");
            Console.WriteLine("Subject Code: " + sub2.SubjectCode);
            Console.WriteLine("Subject Name: " + sub2.SubjectName);
            Console.WriteLine("Subject Cost: " + sub2.SubjectCost);
            Console.WriteLine();

            // Change values 
            sub2.SubjectCode = "ICT40120";
            sub2.SubjectName = "Certificate IV in Information Technology";
            sub2.SubjectCost = 5200f;

            Console.WriteLine("After changes:");
            Console.WriteLine("Subject Code: " + sub2.SubjectCode);
            Console.WriteLine("Subject Name: " + sub2.SubjectName);
            Console.WriteLine("Subject Cost: " + sub2.SubjectCost);
            Console.WriteLine();
     
            // Testing ToString()
            Console.WriteLine("---- ToString() test ----");

            Console.WriteLine(sub2);
            Console.WriteLine();

            Console.WriteLine("\n================= END TESTING =================");



            // --------------------------------------------------
            // Testing Enrolment class
            // --------------------------------------------------
       
            Console.WriteLine("\n================= ENROLMENT CLASS TEST =================\n");

            // Testing no-arg constructors
            Console.WriteLine("---- No-arg constructor test ----");

            Enrolment e1 = new Enrolment();
            Console.WriteLine("Enrolment created with no-arg constructor:");
            Console.WriteLine(e1);
            Console.WriteLine();


            // Testing all-arg constructor
            Console.WriteLine("---- All-arg constructor test ----");

            Subject sub = new Subject("ICT50220", "Diploma of Information Technology", 8500f);
            Enrolment e2 = new Enrolment(
                new DateTime(2026, 3, 4),
                "HD",
                1,
                sub
            );

            Console.WriteLine("Enrolment created with all-arg constructor:");
            Console.WriteLine(e2);
            Console.WriteLine();


            // Testing assessor methods         
            Console.WriteLine("---- Assessor methods test ----");

            Console.WriteLine("Before changes:");
            Console.WriteLine("Date Enrolled: " + e2.EnrolmentDate);
            Console.WriteLine("Grade: " + e2.EnrolmentGrade);
            Console.WriteLine("Semester: " + e2.EnrolmentSem);
            Console.WriteLine("Subject: " + e2.Subject);
            Console.WriteLine();


            // Change values
            e2.EnrolmentDate = DateTime.Today;
            e2.EnrolmentGrade = "Credit";
            e2.EnrolmentSem = 2;
            e2.Subject = new Subject("ICT40120", "Certificate IV in IT", 5200f);

            Console.WriteLine("After changes:");
            Console.WriteLine("Date Enrolled: " + e2.EnrolmentDate);
            Console.WriteLine("Grade: " + e2.EnrolmentGrade);
            Console.WriteLine("Semester: " + e2.EnrolmentSem);
            Console.WriteLine("Subject: " + e2.Subject);
            Console.WriteLine();


            // 4) Test ToString()
            
            Console.WriteLine("---- 4) ToString() test ----");

            Console.WriteLine(e2);
            Console.WriteLine();

            Console.WriteLine("\n================= END TESTING =================");



            // --------------------------------------------------
            // Testing Student class
            // --------------------------------------------------
            
            Console.WriteLine("\n================= STUDENT CLASS TESTS =================\n");

            // Testing no-arg constructor 
            Console.WriteLine("---- No-arg constructor test ----");
            Student s1 = new Student();
            Console.WriteLine("Student created with no-arg constructor:");
            Console.WriteLine(s1);
            Console.WriteLine();
            
            // Testing studentID only
            Console.WriteLine("---- StudentID-only constructor test ----");

            Student sID = new Student(555555);
            Console.WriteLine("Student created with studentID-only constructor:");
            Console.WriteLine("StudentID: " + sID.StudentID);
            Console.WriteLine(sID);
            Console.WriteLine();

            // Testing all-arg constructor 
            Console.WriteLine("---- All-arg constructor test ----");
            Address addr1 = new Address(120, "Grote St", "Adelaide", "5000", "SA");
            Enrolment enrol = new Enrolment(); // adjust if your Enrolment has args

            Student s2 = new Student(
                studentID: 123456,
                program: "Diploma of IT (Advanced Programming)",
                dateRegistered: new DateTime(2026, 3, 4),
                enrolment: enrol,
                name: "Julia",
                email: "juliasalles@gmail.com",
                phoneNumber: "0412345678",
                address: addr1
            );

            Console.WriteLine("Student created with all-arg constructor:");
            Console.WriteLine(s2);
            Console.WriteLine();

            // test assessor methods
            Console.WriteLine("---- Assessor methods test ----");

            Console.WriteLine("Before changes:");
            Console.WriteLine($"StudentID: {s2.StudentID}");
            Console.WriteLine($"Program: {s2.StudentProgram}");
            Console.WriteLine($"Reg Date: {s2.StudentRegDate:d}");
            Console.WriteLine($"Enrolment: {s2.Enrolment}");
            Console.WriteLine($"Name (from Person): {s2.PersonName}");
            Console.WriteLine($"Email (from Person): {s2.PersonEmail}");
            Console.WriteLine($"Phone (from Person): {s2.PersonNum}");
            Console.WriteLine($"Address (from Person): {s2.Address}");
            Console.WriteLine();

            // Change Student fields
            s2.StudentID = 999999;
            s2.StudentProgram = "Certificate IV in IT";
            s2.StudentRegDate = DateTime.Today.AddDays(-10);
            s2.Enrolment = new Enrolment();

            // Change Person fields (because Student inherits Person)
            s2.PersonName = "Julia Salles";
            s2.PersonEmail = "julia.new@email.com";
            s2.PersonNum = "0499999999";
            s2.Address = new Address(32, "Angas St", "Adelaide", "5000", "SA");

            Console.WriteLine("After changes:");
            Console.WriteLine($"StudentID: {s2.StudentID}");
            Console.WriteLine($"Program: {s2.StudentProgram}");
            Console.WriteLine($"Reg Date: {s2.StudentRegDate:d}");
            Console.WriteLine($"Enrolment: {s2.Enrolment}");
            Console.WriteLine($"Name (from Person): {s2.PersonName}");
            Console.WriteLine($"Email (from Person): {s2.PersonEmail}");
            Console.WriteLine($"Phone (from Person): {s2.PersonNum}");
            Console.WriteLine($"Address (from Person): {s2.Address}");
            Console.WriteLine();

            // testing to string
            Console.WriteLine("---- ToString() test after changes ----");
            Console.WriteLine(s2);
            Console.WriteLine();

            Console.WriteLine("\n================= END TESTING =================");
        }
    }
}
