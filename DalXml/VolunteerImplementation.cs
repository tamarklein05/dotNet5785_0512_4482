namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

/// <summary>
/// Implementation of the IVolunteer interface for managing volunteers using XML data storage.
/// </summary>
internal class VolunteerImplementation : IVolunteer
{
    #region Create
    /// <summary>
    /// Adds a new volunteer to the data store.
    /// </summary>
    /// <param name="item">The volunteer to create.</param>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public void Create(Volunteer item)
    {
        List<Volunteer> Volunteers = XMLTools.LoadListFromXMLSerializer<Volunteer>(Config.s_volunteers_xml);
        if (Read(item.Id) != null)
            throw new DalAlreadyExistsException($"Volunteer with ID {item.Id} already exist");
        else
            Volunteers.Add(item);
        XMLTools.SaveListToXMLSerializer(Volunteers, Config.s_volunteers_xml);
    }
    #endregion

    #region Delete
    /// <summary>
    /// Deletes a volunteer by their unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the volunteer to delete.</param>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public void Delete(int id)
    {
        List<Volunteer> Volunteers = XMLTools.LoadListFromXMLSerializer<Volunteer>(Config.s_volunteers_xml);
        if (Volunteers.RemoveAll(it => it.Id == id) == 0)
            throw new DalDoesNotExistException($"Volunteer with ID={id} does Not exist");
        XMLTools.SaveListToXMLSerializer(Volunteers, Config.s_volunteers_xml);
    }

    /// <summary>
    /// Deletes all volunteers from the data store.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XMLTools.SaveListToXMLSerializer(new List<Volunteer>(), Config.s_volunteers_xml);
    }
    #endregion

    #region Read
    /// <summary>
    /// Retrieves a volunteer by their unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the volunteer to retrieve.</param>
    /// <returns>The volunteer if found; otherwise, null.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public Volunteer? Read(int id)
    {
        List<Volunteer> Volunteers = XMLTools.LoadListFromXMLSerializer<Volunteer>(Config.s_volunteers_xml);
        return Volunteers.FirstOrDefault(item => item.Id == id);
    }

    /// <summary>
    /// Retrieves the first volunteer that matches the specified condition.
    /// </summary>
    /// <param name="filter">A function to filter the volunteers.</param>
    /// <returns>The matching volunteer if found; otherwise, null.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(Func<Volunteer, bool> filter)
    {
        List<Volunteer> Volunteers = XMLTools.LoadListFromXMLSerializer<Volunteer>(Config.s_volunteers_xml);
        return Volunteers.FirstOrDefault(filter);
    }

    /// <summary>
    /// Retrieves all volunteers. If a filter is provided, returns only the matching volunteers.
    /// </summary>
    /// <param name="filter">An optional function to filter the volunteers.</param>
    /// <returns>An enumerable collection of volunteers.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Volunteer> ReadAll(Func<Volunteer, bool>? filter = null)
    {
        List<Volunteer> Volunteers = XMLTools.LoadListFromXMLSerializer<Volunteer>(Config.s_volunteers_xml);
        return filter == null ? Volunteers : Volunteers.Where(filter);
    }
    #endregion

    #region Update
    /// <summary>
    /// Updates an existing volunteer in the data store.
    /// </summary>
    /// <param name="item">The updated volunteer.</param>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public void Update(Volunteer item)
    {
        List<Volunteer> Volunteers = XMLTools.LoadListFromXMLSerializer<Volunteer>(Config.s_volunteers_xml);
        if (Volunteers.RemoveAll(it => it.Id == item.Id) == 0)
            throw new DalDoesNotExistException($"Volunteer with ID={item.Id} does Not exist");
        Volunteers.Add(item);
        XMLTools.SaveListToXMLSerializer(Volunteers, Config.s_volunteers_xml);
    }
    #endregion
}

