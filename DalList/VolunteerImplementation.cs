
namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;

public class VolunteerImplementation : IVolunteer
{
    public void Create(Volunteer item)
    {
        if(Read(item.Id) != null)
        {
            throw new NotImplementedException($"Student with ID={item.Id} already exist");
        }
        else
        {
            DataSource.Volunteers.Add(item);
        }
    }

    public void Delete(int id)
    {
        if (Read(id) == null)
        {
            throw new NotImplementedException($"Student with ID={id} does Not exist");
        }
        else
        {
            DataSource.Volunteers.Remove(Read(id));
        }
    }

    public void DeleteAll()
    {
        DataSource.Volunteers.Clear();
    }

    public Volunteer? Read(int id)
    {
        foreach (Volunteer item in DataSource.Volunteers)
        {
            if (id == item.Id)
                return item;
        }
        return null;
    }

    public List<Volunteer> ReadAll()
    {
        return new List<Volunteer>(DataSource.Volunteers);
    }

    public void Update(Volunteer item)
    {
        if(Read(item.Id) != null)
        {
            DataSource.Volunteers.Remove(Read(item.Id));
            DataSource.Volunteers.Add(item);
        }
        throw new NotImplementedException($"Student with ID={item.Id} does Not exist");
    }
}
