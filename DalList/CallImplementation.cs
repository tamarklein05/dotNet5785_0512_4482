namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;

/// <summary>
/// Implementation of the ICall interface for managing Call objects.
/// </summary>
internal class CallImplementation : ICall
{
    /// <summary>
    /// Creates a new call and adds it to the data source. 
    /// The call ID is automatically assigned by the configuration.
    /// </summary>
    /// <param name="item">The call object to create.</param>
    public void Create(Call item)
    {
        int newId = Config.NextCallId; // Get next unique ID for the call.
        Call copy = item with { Id = newId };
        DataSource.Calls.Add(copy);

    }
    
    /// <summary>
    /// Deletes a call by its ID from the data source. 
    /// Throws an exception if the call does not exist.
    /// </summary>
    /// <param name="id">The ID of the call to delete.</param>
    public void Delete(int id)
    {
        if (Read(id) == null)
        {
            throw new NotImplementedException($"Call with ID={id} doesn't exist");
        }
        else
        {
            DataSource.Calls.Remove(Read(id));
        }
    }
    /// <summary>
    /// Deletes all calls from the data source.
    /// </summary>
    public void DeleteAll()
    {
        DataSource.Calls.Clear();
    }
    /// <summary>
    /// Reads a specific call by its ID from the data source.
    /// Returns null if the call with the specified ID is not found.
    /// </summary>
    /// <param name="id">The ID of the call to read.</param>
    /// <returns>The call object if found, otherwise null.</returns>
    public Call? Read(int id)
    {

        return DataSource.Calls.FirstOrDefault(item => item.Id == id);
    }

    public Call? Read(Func<Call, bool> filter)
    {
        foreach (Call item in DataSource.Calls)
        {
            if (filter(item))
                return item;
        }
        return null;
    }
    /// <summary>
    /// Reads all calls from the data source.
    /// </summary>
    /// <returns>A list of all call objects.</returns>
    public IEnumerable<Call> ReadAll(Func< Call, bool>? filter = null)
       => filter != null
        ? from item in DataSource.Calls
          where filter(item)
          select item
        : from item in DataSource.Calls
          select item;

    /// <summary>
    /// Updates an existing call. If the call doesn't exist, throws an exception.
    /// </summary>
    /// <param name="item">The updated call object.</param>
    public void Update(Call item)
    {
        if (Read(item.Id) != null)
        {
            DataSource.Calls.Remove(Read(item.Id));
            DataSource.Calls.Add(item);
        }
        throw new NotImplementedException($"Call with ID={item.Id} doesn't exist");
    }
}
