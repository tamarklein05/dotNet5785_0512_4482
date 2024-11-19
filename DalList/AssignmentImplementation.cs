namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
/// <summary>
/// Implementation of the IAssignment interface for managing Assignment objects.
/// </summary>
public class AssignmentImplementation : IAssignment
{
    /// <summary>
    /// Creates a new assignment. Throws an exception if an assignment with the same ID already exists.
    /// </summary>
    /// <param name="item">The assignment to create.</param>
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
    /// <summary>
    /// Deletes an assignment by ID. Throws an exception if the assignment does not exist.
    /// </summary>
    /// <param name="id">The ID of the assignment to delete.</param>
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

    /// <summary>
    /// Deletes all assignments.
    /// </summary>
    public void DeleteAll()
    {
        DataSource.Assignments.Clear();
    }

    /// <summary>
    /// Reads an assignment by ID. Returns null if no assignment with the specified ID exists.
    /// </summary>
    /// <param name="id">The ID of the assignment to read.</param>
    /// <returns>The assignment if found; otherwise, null.</returns>
    public Assignment? Read(int id)
    {
        foreach (Assignment item in DataSource.Assignments)
        {
            if (id == item.Id)
                return item;
        }
        return null;
    }

    /// <summary>
    /// Reads all assignments.
    /// </summary>
    /// <returns>A list of all assignments.</returns>
    public List<Assignment> ReadAll()
    {
        return new List<Assignment>(DataSource.Assignments);
    }

    /// <summary>
    /// Updates an existing assignment. Throws an exception if the assignment does not exist.
    /// </summary>
    /// <param name="item">The assignment to update.</param>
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
