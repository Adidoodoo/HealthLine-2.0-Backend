namespace HealthLine.Services
{
    public static class FilipinoTime
    {
        private static readonly TimeSpan Offset = TimeSpan.FromHours(8);

        public static DateTime NowPh => DateTime.UtcNow + Offset;

        public static DateOnly TodayPh => DateOnly.FromDateTime(NowPh);

        public static DateTime ToPh(DateTime utc) =>
            (utc.Kind == DateTimeKind.Local ? utc.ToUniversalTime() : utc) + Offset;

        public static DateTime StartOfDayUtc(DateOnly phDate) =>
            DateTime.SpecifyKind(phDate.ToDateTime(TimeOnly.MinValue) - Offset, DateTimeKind.Utc);

        public static DateTime EndOfDayUtc(DateOnly phDate) =>
            StartOfDayUtc(phDate.AddDays(1)).AddTicks(-1);

        public static int AgeOn(DateOnly birthdate, DateOnly onDate)
        {
            var age = onDate.Year - birthdate.Year;
            if (birthdate > onDate.AddYears(-age))
                age--;
            return age;
        }
    }
}
