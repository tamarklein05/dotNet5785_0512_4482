namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

/// <summary>
/// Implementation of the ICall interface for managing Call objects.
/// </summary>
internal class CallImplementation : ICall
{
    #region Create
    /// <summary>
    /// Creates a new call and adds it to the data source. 
    /// The call ID is automatically assigned by the configuration.
    /// </summary>
    /// <param name="item">The call object to create.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Call item)
    {
        int newId = Config.NextCallId; // Get next unique ID for the call.
        Call copy = item with { Id = newId };
        DataSource.Calls.Add(copy);
    }
    #endregion

    #region Delete
    /// <summary>
    /// Deletes a call by its ID from the data source. 
    /// Throws an exception if the call does not exist.
    /// </summary>
    /// <param name="id">The ID of the call to delete.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        var assignment = Read(id);
        if (assignment == null)
        {
            throw new DalDoesNotExistException($"Call with ID={id} doesn't exist");
        }
        else
        {
            DataSource.Calls.Remove(assignment);
        }
    }

    /// <summary>
    /// Deletes all calls from the data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.Calls.Clear();
    }
    #endregion

    #region Read
    /// <summary>
    /// Reads a specific call by its ID from the data source.
    /// Returns null if the call with the specified ID is not found.
    /// </summary>
    /// <param name="id">The ID of the call to read.</param>
    /// <returns>The call object if found, otherwise null.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(int id)
    {
        return DataSource.Calls.FirstOrDefault(item => item.Id == id);
    }

    /// <summary>
    /// Retrieves the first Call object from the data source that matches the specified filter condition.
    /// </summary>
    /// <param name="filter">A function that defines the condition to filter the Call objects.</param>
    /// <returns>
    /// The first Call object that satisfies the filter condition, or null if no matching object is found.
    /// </returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(Func<Call, bool> filter)
    {
        return DataSource.Calls.FirstOrDefault(filter);
    }

    /// <summary>
    /// Retrieves all Call objects from the data source, optionally filtered by a specified condition.
    /// </summary>
    /// <param name="filter">
    /// An optional function that defines a condition to filter the Call objects.
    /// If no filter is provided (null), all Call objects are returned.
    /// </param>
    /// <returns>
    /// An IEnumerable of Call objects that match the filter condition, or all Call objects if no filter is specified.
    /// </returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Call> ReadAll(Func<Call, bool>? filter = null)
       => filter != null
        ? from item in DataSource.Calls
          where filter(item)
          select item
        : from item in DataSource.Calls
          select item;
    #endregion

    #region Update
    /// <summary>
    /// Updates an existing call. If the call doesn't exist, throws an exception.
    /// </summary>
    /// <param name="item">The updated call object.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Call item)
    {
        var assignment = Read(item.Id);
        if (assignment != null)
        {
            DataSource.Calls.Remove(assignment);
            DataSource.Calls.Add(item);
        }
        throw new DalDoesNotExistException($"Call with ID={item.Id} doesn't exist");
    }
    #endregion
}
