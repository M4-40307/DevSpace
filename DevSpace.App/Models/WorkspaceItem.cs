using DevSpace.App.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevSpace.App.Models
{
    /// <summary>
    /// Abstract base class for all items in the DevSpace system.
    /// Defines the shared fields common to every item type.
    /// </summary>
    public abstract class WorkspaceItem : ISearchable, ITaggable
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> Tags { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        protected WorkspaceItem(string name, string description)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Tags = new List<string>();
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }


    }
}
