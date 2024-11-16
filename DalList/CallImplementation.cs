
namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;

public class CallImplementation : ICall
{
    public void Create(Call item)
    {
        int newId = Config.NextCallId;
        Call copy = item with { Id = newId };
        DataSource.Calls.Add(copy);

    }

    public void Delete(int id)
    {
        if (Read(id) == null)
        {
            throw new NotImplementedException($"Student with ID={id} doesn't exist");
        }
        else
        {
            DataSource.Calls.Remove(Read(id));
        }
    }

    public void DeleteAll()
    {
        DataSource.Calls.Clear();
    }

    public Call? Read(int id)
    {
        foreach (Call item in DataSource.Calls)
        {
            if (id == item.Id)
                return item;
        }
        return null;
    }

    public List<Call> ReadAll()
    {
        return new List<Call>(DataSource.Calls);
    }

    public void Update(Call item)
    {
        if (Read(item.Id) != null)
        {
            DataSource.Calls.Remove(Read(item.Id));
            DataSource.Calls.Add(item);
        }
        throw new NotImplementedException($"Student with ID={item.Id} doesn't exist");
    }
}
