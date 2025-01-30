
using DalApi;

namespace Helpers;

/// <summary>
/// Provides methods to manage assignments.
/// </summary>
internal static class AssignmentManager
{
    private static IDal s_dal = Factory.Get;

    /// <summary>
    /// Finds the last assignment for a given call ID.
    /// </summary>
    /// <param name="id">The ID of the call.</param>
    /// <returns>The last assignment for the call, or null if no assignments are found.</returns>
    internal static DO.Assignment? FindLastAssignment(int id)
    {
        IEnumerable<DO.Assignment>? assignments;
        lock (AdminManager.BlMutex)
        {
            assignments = s_dal.Assignment.ReadAll(a => a.CallId == id);
        }
        return assignments?.OrderByDescending(a => a.Id)?.FirstOrDefault();
    }
}
