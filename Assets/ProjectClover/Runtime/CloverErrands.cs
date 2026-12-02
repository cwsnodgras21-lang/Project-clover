namespace ProjectClover
{
    public sealed class CloverErrand
    {
        public string Id;
        public string Resident;
        public string Title;
        public string Ask;
        public string Reward;
        public string After;
        public int Count;
        public string IdPrefix;
    }

    public static class CloverErrands
    {
        public const string WorldId = "clover-village";

        public static readonly CloverErrand Clovers = new()
        {
            Id = "village-clovers",
            Resident = "Saffron",
            Title = "Clover Errand",
            Ask = "The breeze scattered five lucky clovers. Could you gather them?",
            Reward = "Every clover! Please take this Daisy Pin for your hat.",
            After = "That Daisy Pin looks perfect on you.",
            Count = 5,
            IdPrefix = "village-clover-"
        };

        public static readonly CloverErrand Berries = new()
        {
            Id = "village-berries",
            Resident = "Pip",
            Title = "Berry Errand",
            Ask = "The birds shook three berries off the hedge. Could you gather them?",
            Reward = "Sweet as summer. Please take this Berry Ribbon for your hat.",
            After = "That Berry Ribbon looks cheerful on you.",
            Count = 3,
            IdPrefix = "village-berry-"
        };

        public static readonly CloverErrand[] All = { Clovers, Berries };
    }
}
