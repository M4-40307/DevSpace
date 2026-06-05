using System;
using System.Collections.Generic;
using System.Text;

namespace DevSpace.App.Models
{
    /// <summary>
    /// A small practice task, exam problem, or experiment. Not a full project.
    /// </summary>
    public class Exercise : WorkspaceItem
    {
        public string CourseName { get; set; }
        public string? RootPath { get; set; }

        public Exercise(string name, string description, string courseName)
            : base(name, description)
        {
            CourseName = courseName;
        }
        public override List<string> GetSearchTokens()
        {
            var tokens = new List<string> { Name, Description };
            tokens.AddRange(Tags);
            return tokens;
        }
    }
}
