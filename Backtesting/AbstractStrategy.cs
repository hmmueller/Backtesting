namespace de.hmmueller.Backtesting;

using ScottPlot;
using System;
using System.Collections.Generic;

public abstract class AbstractStrategy : IStrategy {
    public virtual string Description => GetType().Name;
    public virtual double MoveToActPlusFeePlusHalfSpread_pc => 1.0;
    public abstract string? IfIn(SortedList<DateTime, double> values, DateTime boughtAt, DateTime prevT, DateTime t);
    public abstract string? IfOut(SortedList<DateTime, double> values, DateTime prevT, DateTime t);
    public virtual void AddLinesTo(SortedList<DateTime, double> values, Statistics stat, ScottPlot.MarkerShape markerShape) { }

    public static (double, double) AvgStddev(SortedList<DateTime, double> values, DateTime t, TimeSpan dt) {
        IEnumerable<KeyValuePair<DateTime, double>> window = values.Where(kvp => kvp.Key >= t - dt && kvp.Key <= t);
        int n = window.Count();
        double avg = window.Sum(kvp => kvp.Value) / n;
        double sum2 = window.Sum(kvp => (kvp.Value - avg) * (kvp.Value - avg));
        double stddev = n > 1 ? Math.Sqrt(sum2 / (n - 1)) : 0;
        return (avg, stddev);
    }


    public static double Peak(SortedList<DateTime, double> values, DateTime t, TimeSpan dt) {
        IEnumerable<KeyValuePair<DateTime, double>> window = values.Where(kvp => kvp.Key >= t - dt && kvp.Key <= t);
        return window.Max(kvp => kvp.Value);
    }
}
