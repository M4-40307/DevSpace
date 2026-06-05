using System;
using System.Collections.Generic;
using System.Text;

namespace DevSpace.App.Models
{
    /// <summary>
    /// Read-only downloaded content such as instructor files or lecture repos.
    /// </summary>
    public class ReferenceMaterial : WorkspaceItem
    {
        public string? RootPath { get; set; }
        public string Source { get; set; }

        public ReferenceMaterial(string name, string description, string source)
            : base(name, description)
        {
            Source = source;
        }
        public override List<string> GetSearchTokens()
        {
            var tokens = new List<string> { Name, Description };
            tokens.AddRange(Tags);
            return tokens;
        }
    }
}