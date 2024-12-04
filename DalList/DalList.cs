using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal;
using DalApi;
using System.Data.SqlTypes;

/// <summary>
/// Implementation of the IDal interface using in-memory collections (list-based storage).
/// </summary>
sealed internal class DalList : IDal
{
    private DalList() { }
    public static DalList Instance => Nested.instance;
    private static class Nested
    {
        internal static readonly DalList instance = new DalList();
    }
    /// <summary>
    /// Provides CRUD operations for Volunteer entities using a specific implementation.
    /// </summary>
    public IVolunteer Volunteer { get; } = new VolunteerImplementation();
    
    /// <summary>
    /// Provides CRUD operations for Call entities using a specific implementation.
    /// </summary>
    public ICall Call { get; } = new CallImplementation();

    /// <summary>
    /// Provides CRUD operations for Assignment entities using a specific implementation.
    /// </summary>
    public IAssignment Assignment { get; } = new AssignmentImplementation();

    /// <summary>
    /// Provides configuration management using a specific implementation.
    /// </summary>
    public IConfig Config { get; } = new ConfigImplementation();

    /// <summary>
    /// Resets the database by deleting all entities and resetting configuration settings.
    /// </summary>
    public void ResetDB()
    {
        Volunteer.DeleteAll();
        Call.DeleteAll();
        Assignment.DeleteAll();
        Config.Reset();
    }
}




