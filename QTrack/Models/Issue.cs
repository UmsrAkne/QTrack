namespace QTrack.Models
{
    public class Issue : BindableBase
    {
        private string summary = string.Empty;
        private string? description = string.Empty;
        private string? type;
        private int entryNo;
        private int rate;
        private IssueState? state;
        private bool isCompleted;
        private TimeSpan estimatedDuration;
        private TimeSpan actualDuration;
        private TimeSpan elapsedTime;
        private string elapsedTimeString = string.Empty;

        public string Id { get; init; } = string.Empty;

        public string IdReadable { get; set; } = string.Empty;

        public bool IsCompleted { get => isCompleted; set => SetProperty(ref isCompleted, value); }

        public string Summary { get => summary; set => SetProperty(ref summary, value); }

        public string? Description { get => description; set => SetProperty(ref description, value); }

        public string? Priority { get; init; }

        public string? Type { get => type; set => SetProperty(ref type, value); }

        public DateTimeOffset? WorkStartedAt { get; set; }

        public IssueState? State
        {
            get => state;
            set
            {
                SetProperty(ref state, value);
                RaisePropertyChanged(nameof(IsInProgress));
            }
        }

        public string? Assignee { get; init; }

        public DateTime UpdatedAt { get; init; }

        public int EntryNo { get => entryNo; set => SetProperty(ref entryNo, value); }

        public int Rate { get => rate; set => SetProperty(ref rate, value); }

        public TimeSpan EstimatedDuration
        {
            get => estimatedDuration;
            set => SetProperty(ref estimatedDuration, value);
        }

        public TimeSpan ActualDuration
        {
            get => actualDuration;
            set => SetProperty(ref actualDuration, value);
        }

        public bool IsInProgress => State == IssueState.InProgress;

        public TimeSpan ElapsedTime { get => elapsedTime; set => SetProperty(ref elapsedTime, value); }

        public string ElapsedTimeString
        {
            get => elapsedTimeString;
            set => SetProperty(ref elapsedTimeString, value);
        }

        public void UpdateElapsedTime(DateTimeOffset now)
        {
            if (WorkStartedAt == null)
            {
                return;
            }

            ElapsedTime = now - WorkStartedAt.Value;

            ElapsedTimeString = ElapsedTime switch
            {
                { TotalMinutes: < 1, } => $"{(int)ElapsedTime.TotalSeconds}s",
                { TotalHours: < 1, } => $"{ElapsedTime.Minutes}m {ElapsedTime.Seconds}s",
                _ => $"{(int)ElapsedTime.TotalHours}h {ElapsedTime.Minutes}m",
            };
        }

        public string GetProjectShortName()
        {
            if (string.IsNullOrWhiteSpace(IdReadable) || !IdReadable.Contains('-'))
            {
                return string.Empty;
            }

            return IdReadable[..IdReadable.LastIndexOf('-')];
        }

        public void Start(DateTimeOffset? workStartedAt = null)
        {
            State = IssueState.InProgress;

            if (workStartedAt != null)
            {
                WorkStartedAt = workStartedAt;
            }
            else
            {
                WorkStartedAt = DateTimeOffset.UtcNow;
            }
        }
    }
}