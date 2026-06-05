using System;
using System.Collections.Generic;
using System.Text;

namespace DevSpace.App.Interfaces
{
    /// <summary>
    /// Defines tag management behavior for workspace items.
    /// </summary>
    public interface ITaggable
    {
        void AddTag(string tag);
        void RemoveTag(string tag);
        bool HasTag(string tag);
    }
}