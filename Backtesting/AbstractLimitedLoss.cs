namespace de.hmmueller.Backtesting;

using ScottPlot;
using System;
using System.Collections.Generic;

public abstract class AbstractLimitedLoss : AbstractStrategy {
    // UNPROVEN

    private DateTime? _lastExit;
    private readonly SortedList<DateTime, double> _watchedValues;
    private readonly TimeSpan _dtPeakAvgStddev;

    protected AbstractLimitedLoss(SortedList<DateTime, double> watchedValues, TimeSpan dtPeakAvgStddev) {
        _watchedValues = watchedValues;
        _dtPeakAvgStddev = dtPeakAvgStddev;
    }

    protected abstract string? Exit(SortedList<DateTime, double> watchedValues, double peak, DateTime lastEntry, double avg, double stddev, DateTime t);
    protected abstract string? Reenter(SortedList<DateTime, double> watchedValues, DateTime lastExit, double avg, double stddev, DateTime t);

    public override void AddLinesTo(SortedList<DateTime, double> _, Statistics stat, MarkerShape shape) {
        (DateTime prevT, double prevAvg, double prevStddev) = (_watchedValues.Keys.First(), _watchedValues.Values.First(), 0);
        foreach (var kvp in _watchedValues.Skip(1)) {
            (double avg, double stddev) = AvgStddev(_watchedValues, kvp.Key, _dtPeakAvgStddev);
            DateTime t = kvp.Key;
            stat.AddLine(prevT, prevAvg, t, avg, System.Drawing.Color.Blue, shape);
            stat.AddLine(prevT, prevAvg - prevStddev, t, avg - stddev, System.Drawing.Color.Brown, shape);
            stat.AddLine(prevT, prevAvg + prevStddev, t, avg + stddev, System.Drawing.Color.Brown, shape);
            (prevT, prevAvg, prevStddev) = (t, avg, stddev);
        }
    }

    public override string? IfOut(SortedList<DateTime, double> _, DateTime prevT, DateTime t) {
        if (!_lastExit.HasValue) {
            return "1st I";
        } else {
            (double avg, double stddev) = AvgStddev(_watchedValues, t, _dtPeakAvgStddev);
            return Reenter(_watchedValues, _lastExit.Value, avg, stddev, t);
        }
    }

    public override string? IfIn(SortedList<DateTime, double> _, DateTime boughtAt, DateTime prevT, DateTime t) {
        (double avg, double stddev) = AvgStddev(_watchedValues, t, _dtPeakAvgStddev);
        double peak = Peak(_watchedValues, t, t - boughtAt > _dtPeakAvgStddev ? _dtPeakAvgStddev : t - boughtAt);
        string? result = Exit(_watchedValues, peak, boughtAt, avg, stddev, t);
        if (result != null) {
            _lastExit = t;
        }
        return result;
    }
}
