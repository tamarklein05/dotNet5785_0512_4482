using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalApi;

/// <summary>
/// Represents the main Data Access Layer (DAL) interface that provides access to various entity-specific operations.
/// </summary>
public interface IDal
{
    /// <summary>
    /// Gets the interface for performing CRUD operations on Volunteer entities.
    /// </summary>
    IVolunteer Volunteer { get; }

    /// <summary>
    /// Gets the interface for performing CRUD operations on Call entities.
    /// </summary>
    ICall Call { get; }

    /// <summary>
    /// Gets the interface for performing CRUD operations on Assignment entities.
    /// </summary>
    IAssignment Assignment { get; }

    /// <summary>
    /// Gets the interface for managing configuration settings in the DAL.
    /// </summary>
    IConfig Config { get; }
    
    /// <summary>
    /// Resets the database to its initial state, clearing all data and re-initializing it.
    /// </summary>
    void ResetDB();

}
