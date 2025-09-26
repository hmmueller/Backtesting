namespace de.hmmueller.Backtesting;

using System;
using System.Collections.Generic;

public class TrailingLossReenterAtPreviousExit : AbstractLimitedLoss {
    // UNPROVEN
    private readonly double _stop_pc;

    public TrailingLossReenterAtPreviousExit(SortedList<DateTime, double> watchedValues, double stop_pc) 
        : base(watchedValues, TimeSpan.FromDays(10000)) {
        _stop_pc = stop_pc;
    }

    protected override string? Exit(SortedList<DateTime, double> watchedValues, double peak, DateTime lastEntry, double avg, double stddev, DateTime t) {
        return watchedValues[t] < peak * _stop_pc / 100.0 ? "" : null;
    }

    protected override string? Reenter(SortedList<DateTime, double> watchedValues, DateTime lastExit, double avg, double stddev, DateTime t) {
        return watchedValues[t] >= watchedValues[lastExit] ? "" : null;
    }
}
