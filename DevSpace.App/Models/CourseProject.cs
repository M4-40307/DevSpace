using DevSpace.App.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevSpace.App.Models
{
    /// <summary>
    /// A project tied to a specific course, instructor, and semester.
    /// </summary>
    public class CourseProject : Project
    {
        public string CourseName { get; set; }
        public string Instructor { get; set; }
        public string Semester { get; set; }

        public CourseProject(string name, string description, string courseName, string instructor, string semester)
            : base(name, description)
        {
            CourseName = courseName;
            Instructor = instructor;
            Semester = semester;
            ProjectKind = ProjectType.Course;
        }
        public override List<string> GetSearchTokens()
        {
            var tokens = new List<string> { Name, Description };
            tokens.AddRange(Tags);
            return tokens;
        }
    }
}