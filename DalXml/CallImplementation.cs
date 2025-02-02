namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

/// <summary>
/// Provides implementation for managing Call entities in the data layer.
/// </summary>
internal class CallImplementation : ICall
{
    #region Create
    /// <summary>
    /// Adds a new Call entity to the data store.
    /// </summary>
    /// <param name="item">The Call entity to create.</param>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public void Create(Call item)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        int nextId = Config.NextCallId;
        Call copy = item with { Id = nextId };
        Calls.Add(copy);
        XMLTools.SaveListToXMLSerializer(Calls, Config.s_calls_xml);
    }
    #endregion

    #region Delete
    /// <summary>
    /// Deletes a Call entity by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the Call to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the Call with the specified ID does not exist.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public void Delete(int id)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        if (Calls.RemoveAll(it => it.Id == id) == 0)
            throw new DalDoesNotExistException($"Call with ID={id} does Not exist");
        XMLTools.SaveListToXMLSerializer(Calls, Config.s_calls_xml);
    }

    /// <summary>
    /// Deletes all Call entities from the data store.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XMLTools.SaveListToXMLSerializer(new List<Call>(), Config.s_calls_xml);
    }
    #endregion

    #region Read
    /// <summary>
    /// Retrieves a Call entity by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the Call to retrieve.</param>
    /// <returns>The Call entity if found; otherwise, null.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public Call? Read(int id)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        return Calls.FirstOrDefault(item => item.Id == id);
    }

    /// <summary>
    /// Retrieves the first Call entity that matches the specified condition.
    /// </summary>
    /// <param name="filter">A function to filter the Call entities.</param>
    /// <returns>The matching Call entity if found; otherwise, null.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(Func<Call, bool> filter)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        return Calls.FirstOrDefault(filter);
    }

    /// <summary>
    /// Retrieves all Call entities. If a filter is provided, returns only the matching entities.
    /// </summary>
    /// <param name="filter">An optional function to filter the Call entities.</param>
    /// <returns>An enumerable collection of Call entities.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Call> ReadAll(Func<Call, bool>? filter = null)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        return filter == null ? Calls : Calls.Where(filter);
    }
    #endregion

    #region Update
    /// <summary>
    /// Updates an existing Call entity in the data store.
    /// </summary>
    /// <param name="item">The updated Call entity.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the Call with the specified ID does not exist.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public void Update(Call item)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        if (Calls.RemoveAll(it => it.Id == item.Id) == 0)
            throw new DalDoesNotExistException($"Call with ID {item.Id} does Not exist");
        Calls.Add(item);
        XMLTools.SaveListToXMLSerializer(Calls, Config.s_calls_xml);
    }
    #endregion
}
