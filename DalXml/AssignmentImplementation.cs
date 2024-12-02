namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

internal class AssignmentImplementation : IAssignment
{
    static Assignment getAssignment (XElement element)
    {
        return new DO.Assignment()
        {
            Id = element.ToIntNullable("Id") ?? throw new DO.FormatException("can't convert id"),
            CallId = element.ToIntNullable("CallId") ?? throw new DO.FormatException("can't convert call id"),
            VolunteerId = element.ToIntNullable("VolunteerId") ?? throw new DO.FormatException("can't convert volunteer id"),
            TimeOfCall = element.ToDateTimeNullable("TimeOfCall") ?? throw new DO.FormatException("can't convert time of call"),
            EndOfCall = element.ToDateTimeNullable("EndOfCall") ,
            TypeOfEnd = element.ToEnumNullable<CallStatus>("TypeOfEnd") ?? throw new DO.FormatException("can't convert end of call")
        };

    }

    static XElement CreateAssignmentElement(Assignment assignment)
    {
        XElement element = new("Assignment",
            new XElement("Id", assignment.Id),
            new XElement("CallId", assignment.CallId),
            new XElement("VolunteerId", assignment.VolunteerId),
            new XElement("TimeOfCall", assignment.TimeOfCall));
        if (assignment.TypeOfEnd is not null)
            element.Add(new XElement("EndTime", assignment.TypeOfEnd));
        if (assignment.EndOfCall is not null)
            element.Add(new XElement("EndOfCall", assignment.EndOfCall));
        return element;

    }
    public void Create(Assignment item)
    {
        int nextId = Config.NextAssignmentId;
        Assignment assignment = item with { Id = nextId };
        XElement assignmentsRootElem = XMLTools.LoadListFromXMLElement(Config.s_assignments_xml);
        assignmentsRootElem.Add(CreateAssignmentElement(assignment));
        XMLTools.SaveListToXMLElement(assignmentsRootElem, Config.s_assignments_xml);

    }

    public void Delete(int id)
    {
        XElement? AssignmentElem =
        XMLTools.LoadListFromXMLElement(Config.s_assignments_xml).Elements().FirstOrDefault(asm => (int?)asm.Element("Id") == id);
        if(AssignmentElem is null)
        {
           throw new DalDoesNotExistException($"Assignment with ID={id} doesn't exist");
        }
        else
        {
            AssignmentElem.Remove();
            XMLTools.SaveListToXMLElement(AssignmentElem, Config.s_assignments_xml);
        }
    }

    public void DeleteAll()
    {
        XElement assignmentsRootElem = XMLTools.LoadListFromXMLElement(Config.s_assignments_xml);
        assignmentsRootElem.RemoveAll();
        XMLTools.SaveListToXMLElement(assignmentsRootElem, Config.s_assignments_xml); //check
    }

    public Assignment? Read(int id)
    {
        XElement? AssignmentElem =
        XMLTools.LoadListFromXMLElement(Config.s_assignments_xml).Elements().FirstOrDefault(asm => (int?)asm.Element("Id") == id);
        return AssignmentElem is null ? null : getAssignment(AssignmentElem);

    }

    public Assignment? Read(Func<Assignment, bool> filter)
    {
        return XMLTools.LoadListFromXMLElement(Config.s_assignments_xml).Elements().Select(s => getAssignment(s)).FirstOrDefault(filter);
    }

    public IEnumerable<Assignment> ReadAll(Func<Assignment, bool>? filter = null)
    {
        return XMLTools.LoadListFromXMLElement(Config.s_assignments_xml).Elements().Select(s => getAssignment(s)).Where(filter ?? (a => true));
    }

    public void Update(Assignment item)
    {
        XElement assignmentsRootElem = XMLTools.LoadListFromXMLElement(Config.s_assignments_xml);

        (assignmentsRootElem.Elements().FirstOrDefault(asm => (int?)asm.Element("Id") == item.Id)
        ?? throw new DO.DalDoesNotExistException($"Assignment with ID={item.Id} does Not exist")).Remove();
        assignmentsRootElem.Add(new XElement("Assignment", CreateAssignmentElement(item)));

        XMLTools.SaveListToXMLElement(assignmentsRootElem, Config.s_assignments_xml);
    }
}
