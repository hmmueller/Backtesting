namespace de.hmmueller.Backtesting;

using System;
using System.Drawing;
using System.Collections.Generic;
using ScottPlot;

public class TwoStdDevBuySell : AbstractStrategy {
    // UNPROVEN
    private readonly double _avg;
    private readonly bool _waitOnRiseForBuy;
    private readonly bool _waitOnFallForSell;
    private readonly double _low;
    private readonly double _high;

    public TwoStdDevBuySell(double avg, double stdDev_pc, double moveAndFeeAndHalfSpread_pc, bool waitOnRiseForBuy, bool waitOnFallForSell) {
        _avg = avg;
        _low = _avg * (1 - stdDev_pc / 100);
        _high = _avg * (1 + stdDev_pc / 100);
        MoveToActPlusFeePlusHalfSpread_pc = moveAndFeeAndHalfSpread_pc;
        _waitOnRiseForBuy = waitOnRiseForBuy;
        _waitOnFallForSell = waitOnFallForSell;
    }

    public override double MoveToActPlusFeePlusHalfSpread_pc { get; }

    public override void AddLinesTo(SortedList<DateTime, double> values, Statistics stat, MarkerShape shape) {
        stat.AddLine(values.Keys.First(), _avg, values.Last().Key, _avg,   System.Drawing.Color.Blue, shape);
        stat.AddLine(values.Keys.First(), _low, values.Last().Key, _low,   System.Drawing.Color.Brown, shape);
        stat.AddLine(values.Keys.First(), _high, values.Last().Key, _high, System.Drawing.Color.Brown, shape);
    }


    public override string? IfOut(SortedList<DateTime, double> values, DateTime prevT, DateTime t) {
        return values[t] <= _low && (_waitOnRiseForBuy ? values[prevT] < values[t] : true) ? "" : null;
    }

    public override string? IfIn(SortedList<DateTime, double> values, DateTime boughtAt, DateTime prevT, DateTime t) {
        return values[t] >= _high && (_waitOnFallForSell ? values[prevT] > values[t] : true) ? "" : null;
    }
}
