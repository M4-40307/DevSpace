using System;
using System.Collections.Generic;
using System.Text;

namespace DevSpace.App.Models
{
    /// <summary>
    /// Represents a work session — a logged period of time spent on a task.
    /// Linked to one or more workspace items via their IDs.
    /// </summary>
    public class Session : WorkspaceItem
    {
        public string Content { get; set; }
        public List<Guid> RelatedItemIds { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }


        public Session (string name, string description) : base(name, description)
        {
            this.Content = "";
            this.StartTime= DateTime.Now;
            this.RelatedItemIds = new List<Guid>();
        }

        public override List<string> GetSearchTokens()
        {
            var tokens = new List<string> { Name, Description };
            tokens.AddRange(Tags);
            return tokens;
        }
    }
}
