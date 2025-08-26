using System;
using System.Collections.Generic;
using System.Web;
using System.Xml.Linq;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using static System.Collections.Specialized.BitVector32;

namespace MVCDemo1.Models
{
    public class StudentsBusinessLayer
    {
        public Student GetID(int stuID)
        {
            // Use object initializer syntax directly
            Student s = new Student()
            {
                ID = 1,
                Name = "John",
                Gender = "Male",
                Branch = "cse",

                Session = 1
            };


            Student s1 = new Student()
            {
                ID = 2,
                Name = "seJohn",
                Gender = "FeMale",
                Branch = "Ece",

                Session = 1
            };


            return s;
        }
        


public List<Student> GetAllStudents()
{
    return new List<Student>
    {
        new Student { ID = 1, Name = "John", Gender = "Male", Branch = "CSE", Session = 1 },
        new Student { ID = 2, Name = "SeJohn", Gender = "Female", Branch = "ECE", Session = 1 }
    };
}


    }
}
