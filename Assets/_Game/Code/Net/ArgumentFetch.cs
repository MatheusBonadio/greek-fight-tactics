using Game.Core;

namespace Game.Net
{
    public enum ArgumentFetchStatus
    {
        Delivered,
        Invalid,
        Unavailable,
        Refused,
        Cancelled
    }

    public readonly struct ArgumentFetch
    {
        public readonly ArgumentFetchStatus Status;
        public readonly Argument Argument;
        public readonly int Attempts;
        public readonly string Error;

        private ArgumentFetch(ArgumentFetchStatus status, Argument argument, int attempts, string error)
        {
            Status = status;
            Argument = argument;
            Attempts = attempts;
            Error = error;
        }

        public bool IsDelivered => Status == ArgumentFetchStatus.Delivered;

        public static ArgumentFetch Delivered(Argument argument, int attempts) => new(ArgumentFetchStatus.Delivered, argument, attempts, null);

        public static ArgumentFetch Invalid(int attempts, string error) => new(ArgumentFetchStatus.Invalid, default, attempts, error);

        public static ArgumentFetch Unavailable(int attempts, string error) => new(ArgumentFetchStatus.Unavailable, default, attempts, error);

        public static ArgumentFetch Refused(int attempts, string error) => new(ArgumentFetchStatus.Refused, default, attempts, error);

        public static ArgumentFetch Cancelled() => new(ArgumentFetchStatus.Cancelled, default, 0, null);
    }
}
