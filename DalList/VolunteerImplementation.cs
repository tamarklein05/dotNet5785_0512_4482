namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

/// <summary>
/// Implementation of the IVolunteer interface for managing Volunteer objects.
/// Provides methods to create, read, update, and delete volunteers in the system.
/// </summary>
internal class VolunteerImplementation : IVolunteer
{
    #region Create
    /// <summary>
    /// Creates a new volunteer and adds it to the data source.
    /// Throws an exception if a volunteer with the same ID already exists.
    /// </summary>
    /// <param name="item">The volunteer object to create.</param>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public void Create(Volunteer item)
    {
        if (Read(item.Id) != null)
        {
            throw new DalAlreadyExistsException($"Volunteer with ID={item.Id} already exist");
        }
        else
        {
            DataSource.Volunteers.Add(item);
        }
    }
    #endregion

    #region Delete
    /// <summary>
    /// Deletes a volunteer by its ID.
    /// Throws an exception if the volunteer does not exist.
    /// </summary>
    /// <param name="id">The ID of the volunteer to delete.</param>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public void Delete(int id)
    {
        var volunteer = Read(id);
        if (volunteer == null)
        {
            throw new DalDoesNotExistException($"Volunteer with ID={id} does Not exist");
        }
        else
        {
            DataSource.Volunteers.Remove(volunteer);
        }
    }

    /// <summary>
    /// Deletes all volunteers from the data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public void DeleteAll()
    {
        DataSource.Volunteers.Clear();
    }
    #endregion

    #region Read
    /// <summary>
    /// Reads a specific volunteer by its ID.
    /// Returns null if the volunteer is not found.
    /// </summary>
    /// <param name="id">The ID of the volunteer to read.</param>
    /// <returns>The volunteer object if found, otherwise null.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public Volunteer? Read(int id)
    {
        return DataSource.Volunteers.FirstOrDefault(item => item.Id == id);
    }

    /// <summary>
    /// Retrieves the first Volunteer object from the data source that matches the specified filter condition.
    /// </summary>
    /// <param name="filter">A function that defines the condition to filter the Volunteer objects.</param>
    /// <returns>
    /// The first Volunteer object that satisfies the filter condition, or null if no matching object is found.
    /// </returns>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public Volunteer? Read(Func<Volunteer, bool> filter)
    {
        return DataSource.Volunteers.FirstOrDefault(filter);
    }

    /// <summary>
    /// Retrieves all Volunteer objects from the data source, optionally filtered by a specified condition.
    /// </summary>
    /// <param name="filter">
    /// An optional function that defines a condition to filter the Volunteer objects.
    /// If no filter is provided (null), all Volunteer objects are returned.
    /// </param>
    /// <returns>
    /// An IEnumerable of Volunteer objects that match the filter condition, or all Volunteer objects if no filter is specified.
    /// </returns>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public IEnumerable<Volunteer> ReadAll(Func<Volunteer, bool>? filter = null)
        // If a filter is provided, use LINQ to return only the items that satisfy the filter condition.
        => filter != null
        ? from item in DataSource.Volunteers
          where filter(item)
          select item
        // If no filter is provided, return all items in the data source.
        : from item in DataSource.Volunteers
          select item;
    #endregion

    #region Update
    /// <summary>
    /// Updates an existing volunteer in the data source.
    /// Throws an exception if the volunteer does not exist.
    /// </summary>
    /// <param name="item">The updated volunteer object.</param>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public void Update(Volunteer item)
    {
        var volunteer = Read(item.Id);
        if (volunteer != null)
        {
            DataSource.Volunteers.Remove(volunteer);
            DataSource.Volunteers.Add(item);
        }
        throw new DalDoesNotExistException($"Volunteer with ID={item.Id} does Not exist");
    }
    #endregion
}
