namespace de.hmmueller.Backtesting;

using System;
using System.Collections.Generic;

public class TrailingLossReenterAtPreviousExitOld : AbstractStrategy {
    // UNPROVEN
    private readonly double _stop_pc;

    private double _peak;
    private double _goInAbove;
    public TrailingLossReenterAtPreviousExitOld(double stop_pc) {
        _stop_pc = stop_pc;
    }

    public override string? IfOut(SortedList<DateTime, double> values, DateTime prevT, DateTime t) {
        _peak = Math.Max(_peak, values[t]);

        if (values[t] >= _goInAbove) {
            // value is high enough =: return in.
            return "";
        } else {
            // value is too low =: remain out.
            return null;
        }
    }

    public override string? IfIn(SortedList<DateTime, double> values, DateTime boughtAt, DateTime prevT, DateTime t) {
        _peak = Math.Max(_peak, values[t]);

        if (values[t] < _peak * _stop_pc / 100.0) {
            // value has fallen too low =: go out! But remember to get in above out-value.
            _goInAbove = values[t];
            return "";
        } else {
            // value not fallen =: remain in!
            return null;
        }
    }
}
