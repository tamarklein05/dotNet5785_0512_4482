namespace BlApi;
using BO;

/// <summary>
/// Interface for managing calls.
/// </summary>
public interface ICall : IObservable
{
    /// <summary>
    /// Gets the status of calls.
    /// </summary>
    /// <returns>A collection of call statuses.</returns>
    IEnumerable<int> GetCallsByStatus();

    /// <summary>
    /// Reads all calls with optional filtering and sorting.
    /// </summary>
    /// <param name="filterByProperty">Property to filter by.</param>
    /// <param name="obj">Filter value.</param>
    /// <param name="sortByproperty">Property to sort by.</param>
    /// <returns>A collection of calls.</returns>
    IEnumerable<BO.CallInList> ReadAll(BO.FilterCallInListProperties? filterByProperty, object? obj, BO.SortCallInListProperties? sortByproperty);
    IEnumerable<BO.CallInList> ReadAllByType(BO.TypeOfCall? typeOfCall);
    /// <summary>
    /// Reads a specific call by ID.
    /// </summary>
    /// <param name="callId">The ID of the call.</param>
    /// <returns>The call details.</returns>
    BO.Call Read(int callId);

    /// <summary>
    /// Updates a call.
    /// </summary>
    /// <param name="call">The call to update.</param>
    void Update(BO.Call call);

    /// <summary>
    /// Deletes a call by ID.
    /// </summary>
    /// <param name="id">The ID of the call to delete.</param>
    void Delete(int id);

    /// <summary>
    /// Creates a new call.
    /// </summary>
    /// <param name="call">The call to create.</param>
    void Create(BO.Call call);

    /// <summary>
    /// Gets closed calls for a specific volunteer with optional filtering and sorting.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <param name="filterByproperty">Property to filter by.</param>
    /// <param name="sortByproperty">Property to sort by.</param>
    /// <returns>A collection of closed calls.</returns>
    IEnumerable<BO.ClosedCallInList> GetClosedCalls(int volunteerId, TypeOfCall? filterByproperty, BO.ClosedCallInListProperties? sortByproperty);

    /// <summary>
    /// Gets open calls for a specific volunteer with optional filtering and sorting.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <param name="filterByProperty">Property to filter by.</param>
    /// <param name="sortByproperty">Property to sort by.</param>
    /// <returns>A collection of open calls.</returns>
    IEnumerable<BO.OpenCallInList> GetOpenCalls(int volunteerId,string Address, TypeOfCall? filterByProperty, BO.OpenCallInListProperties? sortByproperty);

    /// <summary>
    /// Updates a call as completed.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <param name="assignmentId">The ID of the assignment.</param>
    void CompletedCallUpdate(int volunteerId, int assignmentId);

    /// <summary>
    /// Updates a call as canceled.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <param name="assignmentId">The ID of the assignment.</param>
    void CanceledCallUpdate(int volunteerId, int assignmentId);

    /// <summary>
    /// Assigns a call to a volunteer.
    /// </summary>
    /// <param name="id">The ID of the volunteer.</param>
    /// <param name="callId">The ID of the call.</param>
    void AssignCall(int id, int callId);
}
