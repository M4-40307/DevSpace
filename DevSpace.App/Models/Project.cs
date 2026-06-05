using DevSpace.App.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevSpace.App.Models
{
    /// <summary>
    ///</summary>
    public abstract class Project : WorkspaceItem
    {
        public string? RootPath { get; set; }
        public ProjectStatus? Status { get; set; }
        public ProjectType? ProjectKind { get; set; }
        public List<Guid> RelatedItemIds { get; set; }

        protected Project(string name, string description) : base(name, description)
        {
            this.RelatedItemIds = new List<Guid>();

        }
    }
}
