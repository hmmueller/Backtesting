namespace de.hmmueller.Backtesting;

using ScottPlot;
using System;
using System.Collections.Generic;

public interface IStrategy {
    string Description { get; }
    double MoveToActPlusFeePlusHalfSpread_pc { get; }
    string? IfOut(SortedList<DateTime, double> values, DateTime prevT, DateTime t);
    string? IfIn(SortedList<DateTime, double> values, DateTime boughtAt, DateTime prevT, DateTime t);
    void AddLinesTo(SortedList<DateTime, double> values, Statistics stat, MarkerShape markerShape);
}
