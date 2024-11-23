namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;

/// <summary>
/// Implementation of the IVolunteer interface for managing Volunteer objects.
/// Provides methods to create, read, update, and delete volunteers in the system.
/// </summary>
internal class VolunteerImplementation : IVolunteer
{
    /// <summary>
    /// Creates a new volunteer and adds it to the data source.
    /// Throws an exception if a volunteer with the same ID already exists.
    /// </summary>
    /// <param name="item">The volunteer object to create.</param>
    public void Create(Volunteer item)
    {
        if (Read(item.Id) != null)
        {
            throw new NotImplementedException($"Volunteer with ID={item.Id} already exist");
        }
        else
        {
            DataSource.Volunteers.Add(item);
        }
    }

    /// <summary>
    /// Deletes a volunteer by its ID.
    /// Throws an exception if the volunteer does not exist.
    /// </summary>
    /// <param name="id">The ID of the volunteer to delete.</param>
    public void Delete(int id)
    {
        if (Read(id) == null)
        {
            throw new NotImplementedException($"Volunteer with ID={id} does Not exist");
        }
        else
        {
            DataSource.Volunteers.Remove(Read(id));
        }
    }

    /// <summary>
    /// Deletes all volunteers from the data source.
    /// </summary>
    public void DeleteAll()
    {
        DataSource.Volunteers.Clear();
    }

    /// <summary>
    /// Reads a specific volunteer by its ID.
    /// Returns null if the volunteer is not found.
    /// </summary>
    /// <param name="id">The ID of the volunteer to read.</param>
    /// <returns>The volunteer object if found, otherwise null.</returns>
    public Volunteer? Read(int id)
    {

        return DataSource.Volunteers.FirstOrDefault(item => item.Id == id);
    }

    public Volunteer? Read (Func<Volunteer, bool> filter)
    {
        foreach(Volunteer item in DataSource.Volunteers)
        {
            if (filter(item))
                return item;
        }
        return null;
    }

    /// <summary>
    /// Reads all volunteers from the data source.
    /// </summary>
    /// <returns>A list of all volunteer objects.</returns>
    public IEnumerable<Volunteer> ReadAll(Func<Volunteer, bool>? filter = null)
       => filter != null
        ? from item in DataSource.Volunteers
          where filter(item)
          select item
        : from item in DataSource.Volunteers
          select item;
        

    /// <summary>
    /// Updates an existing volunteer in the data source.
    /// Throws an exception if the volunteer does not exist.
    /// </summary>
    /// <param name="item">The updated volunteer object.</param>
    public void Update(Volunteer item)
    {
        if(Read(item.Id) != null)
        {
            DataSource.Volunteers.Remove(Read(item.Id));
            DataSource.Volunteers.Add(item);
        }
        throw new NotImplementedException($"Volunteer with ID={item.Id} does Not exist");
    }
}
