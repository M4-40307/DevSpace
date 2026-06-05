using System;
using System.Collections.Generic;
using System.Text;

namespace DevSpace.App.Interfaces
{
    /// <summary>
    /// Exposes search tokens for the DevSpace search engine.
    /// Implemented by all searchable workspace items.
    /// </summary>
    public interface ISearchable
    {
        List<string> GetSearchTokens();
    }
}
