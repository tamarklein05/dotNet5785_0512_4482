namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;

public class AssignmentImplementation : IAssignment
{
    public void Create(Assignment item)
    {
        if (Read(item.Id) != null)
        {
            throw new NotImplementedException($"Assignment with ID={item.Id} already exist");
        }
        else
        {
            DataSource.Assignments.Add(item);
        }
    }

    public void Delete(int id)
    {
        if (Read(id) == null)
        {
            throw new NotImplementedException($"Assignment with ID={id} doesn't exist");
        }
        else
        {
            DataSource.Assignments.Remove(Read(id));
        }
    }

    public void DeleteAll()
    {
        DataSource.Assignments.Clear();
    }

    public Assignment? Read(int id)
    {
        foreach (Assignment item in DataSource.Assignments)
        {
            if (id == item.Id)
                return item;
        }
        return null;
    }

    public List<Assignment> ReadAll()
    {
        return new List<Assignment>(DataSource.Assignments);
    }

    public void Update(Assignment item)
    {
        if (Read(item.Id) != null)
        {
            DataSource.Assignments.Remove(Read(item.Id));
            DataSource.Assignments.Add(item);
        }
        throw new NotImplementedException($"Assignment with ID={item.Id} doesn't exist");
    }
}
