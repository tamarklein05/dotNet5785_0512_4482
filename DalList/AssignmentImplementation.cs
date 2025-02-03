namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

/// <summary>
/// Implementation of the IAssignment interface for managing Assignment objects.
/// </summary>
internal class AssignmentImplementation : IAssignment
{
    /// <summary>
    /// Creates a new assignment. Throws an exception if an assignment with the same ID already exists.
    /// </summary>
    /// <param name="item">The assignment to create.</param>

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public void Create(Assignment item)
    {
        if (Read(item.Id) != null)
        {
            throw new DalAlreadyExistsException($"Assignment with ID={item.Id} already exist");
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

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public void Delete(int id)
    {
        var assignment = Read(id);
        if (assignment == null)
        {
            throw new DalDoesNotExistException($"Assignment with ID={id} doesn't exist");
        }
        else
        {
             DataSource.Assignments.Remove(assignment);
        }
    }

    /// <summary>
    /// Deletes all assignments.
    /// </summary>

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public void DeleteAll()
    {
        DataSource.Assignments.Clear();
    }

    /// <summary>
    /// Reads an assignment by ID. Returns null if no assignment with the specified ID exists.
    /// </summary>
    /// <param name="id">The ID of the assignment to read.</param>
    /// <returns>The assignment if found; otherwise, null.</returns>

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public Assignment? Read(int id)
    {
      return DataSource.Assignments.FirstOrDefault(item => item.Id == id);
    }

    /// <summary>
    /// Retrieves the first Assignment object from the data source that matches the specified filter condition.
    /// </summary>
    /// <param name="filter">A function that defines the condition to filter the Assignment objects.</param>
    /// <returns>
    /// The first Assignment object that satisfies the filter condition, or null if no matching object is found.
    /// </returns>

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public Assignment? Read(Func<Assignment, bool> filter)
    {
        // Uses LINQ's FirstOrDefault to find the first Assignment object that matches the filter.
        return DataSource.Assignments.FirstOrDefault(filter);
    }

    /// <summary>
    /// Retrieves all Assignment objects from the data source, optionally filtered by a specified condition.
    /// </summary>
    /// <param name="filter">
    /// An optional function that defines a condition to filter the Assignment objects.
    /// If no filter is provided (null), all Assignment objects are returned.
    /// </param>
    /// <returns>
    /// An IEnumerable of Assignment objects that match the filter condition, or all Assignment objects if no filter is specified.
    /// </returns>

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public IEnumerable<Assignment> ReadAll(Func<Assignment, bool>? filter = null)
       => filter != null
        ? from item in DataSource.Assignments
          where filter(item)
          select item
        : from item in DataSource.Assignments
          select item;

    /// <summary>
    /// Updates an existing assignment. Throws an exception if the assignment does not exist.
    /// </summary>
    /// <param name="item">The assignment to update.</param>

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public void Update(Assignment item)
    {
        var assignment = Read(item.Id);
        if (assignment != null)
        {
            DataSource.Assignments.Remove(assignment);
            DataSource.Assignments.Add(item);
            return;
        }
        throw new DalDoesNotExistException($"Assignment with ID={item.Id} doesn't exist");
    }
}
