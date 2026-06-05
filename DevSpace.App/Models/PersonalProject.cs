using DevSpace.App.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevSpace.App.Models
{
    /// <summary>
    /// A self-initiated project with no course requirement.
    /// </summary>
    public class PersonalProject : Project
    {
        public string TechStack { get; set; }

        public PersonalProject(string name, string description, string techStack)
            : base(name, description)
        {
            TechStack = techStack;
            ProjectKind = ProjectType.Personal;
        }
        public override List<string> GetSearchTokens()
        {
            var tokens = new List<string> { Name, Description };
            tokens.AddRange(Tags);
            return tokens;
        }
    }
}