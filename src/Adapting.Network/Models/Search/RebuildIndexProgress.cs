namespace Adapting.Network.Models.Search
{
    using System;

    public class RebuildIndexProgress
    {
        private bool _isOver ;

        public int CurrentNumBatch { get; set; }
        public long TotalNumBatch { get; set; }

        public decimal Percentage
        {
            get
            {
                if (TotalNumItems != 0)
                {
                    return (decimal)((CurrentNumItem) * 100) / TotalNumItems;
                }

                return 0;
            }
        }

        public int TotalNumItems { get; set; }
        public int CurrentNumItem { get; set; }

        public bool Error { get; set; }
        public string MessageError { get; set; }
        public bool HasTotal { get; set; }

        public long ElapsedSecondsInLastBatch { get; set; }
        public long ElapsedTotalSeconds { get; set; }

        public string ElapsedTimeInLastBatch
        {
            get
            {
                var timeSpan = TimeSpan.FromMilliseconds(ElapsedSecondsInLastBatch);

                return string.Format("{0:D2}h:{1:D2}m:{2:D2}s:{3:D3}ms",
                                timeSpan.Hours,
                                timeSpan.Minutes,
                                timeSpan.Seconds,
                                timeSpan.Milliseconds);
            }
        }

        public string ElapsedTotalTime
        {
            get
            {
                var timeSpan = TimeSpan.FromMilliseconds(ElapsedTotalSeconds);

                return string.Format("{0:D2}h:{1:D2}m:{2:D2}s:{3:D3}ms",
                                timeSpan.Hours,
                                timeSpan.Minutes,
                                timeSpan.Seconds,
                                timeSpan.Milliseconds);
            }
        }

        public bool IsOver
        {
            get {
                return Percentage == 100 || _isOver;
            }

            set { _isOver = value; }
        }
    }
}
