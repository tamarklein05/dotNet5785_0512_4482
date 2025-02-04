namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

/// <summary>
/// Provides implementation for managing Assignment entities in the data layer.
/// </summary>
internal class AssignmentImplementation : IAssignment
{
    #region Private Methods

    /// <summary>
    /// Converts an XElement to an Assignment object.
    /// </summary>
    /// <param name="element">The XElement representing an assignment.</param>
    /// <returns>An Assignment object.</returns>
    /// <exception cref="DO.DalFormatException">Thrown if required fields cannot be converted.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    static Assignment ConvertToAssignment(XElement element)
    {
        return new DO.Assignment()
        {
            Id = element.ToIntNullable("Id") ?? throw new DO.DalFormatException("can't convert id"),
            CallId = element.ToIntNullable("CallId") ?? throw new DO.DalFormatException("can't convert call id"),
            VolunteerId = element.ToIntNullable("VolunteerId") ?? throw new DO.DalFormatException("can't convert volunteer id"),
            EntryTime = element.ToDateTimeNullable("EntryTime") ?? throw new DO.DalFormatException("can't convert time of call"),
            EndTime = element.ToDateTimeNullable("EndTime"),
            TypeOfEnd = element.ToEnumNullable<DO.TerminationStatus>("TypeOfEnd")
        };
    }

    /// <summary>
    /// Creates an XElement from an Assignment object.
    /// </summary>
    /// <param name="assignment">The Assignment object to convert.</param>
    /// <returns>The XElement representing the assignment.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    static XElement ConvertToElement(Assignment assignment)
    {
        XElement element = new("Assignment",
            new XElement("Id", assignment.Id),
            new XElement("CallId", assignment.CallId),
            new XElement("VolunteerId", assignment.VolunteerId),
            new XElement("EntryTime", assignment.EntryTime));
        if (assignment.TypeOfEnd is not null)
            element.Add(new XElement("TypeOfEnd", assignment.TypeOfEnd));
        if (assignment.EndTime is not null)
            element.Add(new XElement("EndTime", assignment.EndTime));
        return element;
    }

    #endregion

    #region CRUD Methods

    /// <summary>
    /// Creates a new assignment and saves it to the XML data store.
    /// </summary>
    /// <param name="item">The Assignment to create.</param>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public void Create(Assignment item)
    {
        int nextId = Config.NextAssignmentId;
        Assignment assignment = item with { Id = nextId };
        XElement assignmentsRootElem = XMLTools.LoadListFromXMLElement(Config.s_assignments_xml);
        assignmentsRootElem.Add(ConvertToElement(assignment));
        XMLTools.SaveListToXMLElement(assignmentsRootElem, Config.s_assignments_xml);
    }

    /// <summary>
    /// Deletes an assignment by ID.
    /// </summary>
    /// <param name="id">The ID of the assignment to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown if the assignment does not exist.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public void Delete(int id)
    {
        XElement? AssignmentElem =
        XMLTools.LoadListFromXMLElement(Config.s_assignments_xml).Elements().FirstOrDefault(asm => (int?)asm.Element("Id") == id);
        if (AssignmentElem is null)
        {
            throw new DalDoesNotExistException($"Assignment with ID={id} doesn't exist");
        }
        else
        {
            AssignmentElem.Remove();
            XMLTools.SaveListToXMLElement(AssignmentElem, Config.s_assignments_xml);
        }
    }

    /// <summary>
    /// Deletes all assignments from the XML data store.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public void DeleteAll()
    {
        XElement assignmentsRootElem = XMLTools.LoadListFromXMLElement(Config.s_assignments_xml);
        assignmentsRootElem.RemoveAll();
        XMLTools.SaveListToXMLElement(assignmentsRootElem, Config.s_assignments_xml);
    }

    /// <summary>
    /// Reads a single assignment by ID.
    /// </summary>
    /// <param name="id">The ID of the assignment to read.</param>
    /// <returns>The Assignment object, or null if not found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public Assignment? Read(int id)
    {
        XElement? AssignmentElem =
        XMLTools.LoadListFromXMLElement(Config.s_assignments_xml).Elements().LastOrDefault(asm => (int?)asm.Element("Id") == id);
        return AssignmentElem is null ? null : ConvertToAssignment(AssignmentElem);
    }

    /// <summary>
    /// Reads the first assignment that matches a given filter.
    /// </summary>
    /// <param name="filter">A filter function to apply.</param>
    /// <returns>The matching Assignment, or null if none found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public Assignment? Read(Func<Assignment, bool> filter)
    {
        return XMLTools.LoadListFromXMLElement(Config.s_assignments_xml).Elements().Select(s => ConvertToAssignment(s)).FirstOrDefault(filter);
    }

    /// <summary>
    /// Reads all assignments, optionally filtered.
    /// </summary>
    /// <param name="filter">An optional filter function.</param>
    /// <returns>An IEnumerable of matching assignments.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public IEnumerable<Assignment> ReadAll(Func<Assignment, bool>? filter = null)
        => filter == null ?
            XMLTools.LoadListFromXMLElement(Config.s_assignments_xml).Elements().Select(s => ConvertToAssignment(s)) :
            XMLTools.LoadListFromXMLElement(Config.s_assignments_xml).Elements().Select(s => ConvertToAssignment(s)).Where(filter);

    /// <summary>
    /// Updates an existing assignment.
    /// </summary>
    /// <param name="item">The updated Assignment object.</param>
    /// <exception cref="DO.DalDoesNotExistException">Thrown if the assignment does not exist.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)] // stage 7
    public void Update(Assignment item)
    {
        XElement assignmentsRootElem = XMLTools.LoadListFromXMLElement(Config.s_assignments_xml);

        (assignmentsRootElem.Elements().FirstOrDefault(asm => (int?)asm.Element("Id") == item.Id)
        ?? throw new DO.DalDoesNotExistException($"Assignment with ID={item.Id} does Not exist")).Remove();
        assignmentsRootElem.Add(ConvertToElement(item));

        XMLTools.SaveListToXMLElement(assignmentsRootElem, Config.s_assignments_xml);
    }

    #endregion
}
