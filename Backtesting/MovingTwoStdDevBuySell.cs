namespace de.hmmueller.Backtesting;

using ScottPlot;
using System;
using System.Collections.Generic;

public class MovingTwoStdDevBuySell : AbstractStrategy {
    // UNPROVEN
    private readonly TimeSpan _dt;
    private readonly bool _waitOnRiseForBuy;
    private readonly bool _waitOnFallForSell;

    public MovingTwoStdDevBuySell(TimeSpan dt, double moveAndFeeAndHalfSpread_pc, bool waitOnRiseForBuy, bool waitOnFallForSell) {
        _dt = dt;
        MoveToActPlusFeePlusHalfSpread_pc = moveAndFeeAndHalfSpread_pc;
        _waitOnRiseForBuy = waitOnRiseForBuy;
        _waitOnFallForSell = waitOnFallForSell;
    }

    public override double MoveToActPlusFeePlusHalfSpread_pc { get; }

    public override void AddLinesTo(SortedList<DateTime, double> values, Statistics stat, MarkerShape shape) {
        (DateTime prevT, double prevAvg, double prevStddev) = (values.Keys.First(), values.First().Value, 0);
        foreach (var kvp in values.Skip(1)) {
            (double avg, double stddev) = AvgStddev(values, kvp.Key, _dt);
            DateTime t = kvp.Key;
            stat.AddLine(prevT, prevAvg, t, avg, System.Drawing.Color.Blue, shape);
            stat.AddLine(prevT, prevAvg - prevStddev, t, avg - stddev, System.Drawing.Color.Brown, shape);
            stat.AddLine(prevT, prevAvg + prevStddev, t, avg + stddev, System.Drawing.Color.Brown, shape);
            (prevT, prevAvg, prevStddev) = (t, avg, stddev);
        }
    }

    public override string? IfOut(SortedList<DateTime, double> values, DateTime prevT, DateTime t) {
        (double avg, double stddev) = AvgStddev(values, t, _dt);
        return values[t] <= avg - stddev && (_waitOnRiseForBuy ? values[prevT] < values[t] : true) ? "" : null; // cheap enough to go in
    }

    public override string? IfIn(SortedList<DateTime, double> values, DateTime boughtAt, DateTime prevT, DateTime t) {
        (double avg, double stddev) = AvgStddev(values, t, _dt);
        return values[t] >= avg + stddev && (_waitOnFallForSell ? values[prevT] > values[t] : true) ? "" : null;
        //return values[prevT] >= avg + stddev && values[t] <= avg + stddev; // we are falling
    }
}
