using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace HealthLine.Services
{
    public static class DbErrors
    {
        public static bool IsUniqueViolation(DbUpdateException ex) =>
            ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };

        public static bool IsForeignKeyViolation(DbUpdateException ex) =>
            ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation };
    }
}
