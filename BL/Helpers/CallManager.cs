namespace Helpers;
using DalApi;
using Dal;
using BO;

internal static class CallManager
{
    private static IDal s_dal = Factory.Get;

    internal static string GetVolunteerNameByAssignmentId(int assignmentId)
    {
        var assignment = s_dal.Assignment.Read(assignmentId);
        if (assignment == null)
        {
            throw new BlDoesNotExistException("Assignment not found");
        }

        var volunteer = s_dal.Volunteer.Read(assignment.VolunteerId);
        if (volunteer == null)
        {
            throw new BlDoesNotExistException("Volunteer not found");
        }

        return volunteer.Name;
    }
    internal static BO.CallStatus CalculateCallStatus(DO.Call call)
    {
        var assignments =
              from assignment in s_dal.Assignment.ReadAll()
              where assignment.CallId == call.Id
              orderby assignment.EntryTime descending
              select assignment;
        var lastAssignment = assignments.FirstOrDefault();
        var isInCare = lastAssignment != null && !lastAssignment.EndTime.HasValue;
        var isExpired = call.MaxTime.HasValue && call.MaxTime.Value < ClockManager.Now;
        if (isInCare)
        {
            if (call.MaxTime.HasValue && call.MaxTime.Value - ClockManager.Now <= s_dal.Config.RiskRange)
            {
                return BO.CallStatus.TreatmantInRisk;
            }
            return BO.CallStatus.InTreatment;
        }
        else
        {
            if (lastAssignment != null && lastAssignment.EndTime.HasValue)
            {
                return BO.CallStatus.Close;
            }
            else if (isExpired)
            {
                return BO.CallStatus.Expired;
            }
            else if (call.MaxTime.HasValue && call.MaxTime.Value - ClockManager.Now <= s_dal.Config.RiskRange)
            {
                return BO.CallStatus.OpenInRisk;
            }
            return BO.CallStatus.Open;
        }
    }
    internal static TimeSpan? CalculateTotalCallTime(DO.Call call)
    {
        var assignment = s_dal.Assignment.ReadAll().FirstOrDefault(a => a.CallId == call.Id && a.TypeOfEnd == DO.TerminationStatus.Treated);
        if (assignment != null && assignment.EndTime.HasValue)
        {
            return assignment.EndTime.Value - call.OpeningTime;
        }

        return null;
    }
    internal static bool isValidMaxTime(DateTime? maxTime)
    {
        if (!maxTime.HasValue)
        {
            return false;
        }

        return maxTime.Value > ClockManager.Now;
    }
    internal static BO.CurrentStatus CalculateCurrentStatus(DO.Call call)
    {
            var assignments =
               from assignment in s_dal.Assignment.ReadAll()
               where assignment.CallId== call.Id
               orderby assignment.EntryTime descending
               select assignment;

        var lastAssignment = assignments.FirstOrDefault();
        var isInCare = lastAssignment != null && !lastAssignment.EndTime.HasValue;

        if (isInCare)
        {
            if (call.MaxTime.HasValue && call.MaxTime.Value - ClockManager.Now <= s_dal.Config.RiskRange)
            {
                return BO.CurrentStatus.TreatmantInRisk;
            }
            return BO.CurrentStatus.Treatment;
        }

        throw new BlNotImplementedException("The call isn't in treatment at all");
    }
}