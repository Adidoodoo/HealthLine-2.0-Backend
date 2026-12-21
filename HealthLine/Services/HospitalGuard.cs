using HealthLine.Models.Constants;
using Microsoft.EntityFrameworkCore;

namespace HealthLine.Services
{
    public static class HospitalGuard
    {
        public static async Task<(ServiceErrorType Type, string Message)?> CheckActiveAsync(DatabaseContext dbContext, long hospitalId, CancellationToken ct)
        {
            var status = await dbContext.Hospitals
                .Where(h => h.HospitalId == hospitalId)
                .Select(h => h.HospitalActivationStatus)
                .FirstOrDefaultAsync(ct);

            return status switch
            {
                null => (ServiceErrorType.NotFound, "Hospital not found."),
                HospitalActivationStatuses.Active => null,
                HospitalActivationStatuses.Pending => (ServiceErrorType.Forbidden, "This hospital is still pending activation."),
                HospitalActivationStatuses.Suspended => (ServiceErrorType.Forbidden, "This hospital is suspended."),
                _ => (ServiceErrorType.Forbidden, $"This hospital is {status}.")
            };
        }
    }
}
