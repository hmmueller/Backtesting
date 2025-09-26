namespace de.hmmueller.Backtesting;

using System;
using System.Collections.Generic;

public class FixedStopLossReenterAtPreviousExit : AbstractStrategy {
    // UNPROVEN
    private readonly double _stopPc;

    private double _entry;
    private double _goInAbove;
    public FixedStopLossReenterAtPreviousExit(double stopPc) {
        _stopPc = stopPc;
    }

	public override string? IfOut(SortedList<DateTime, double> values, DateTime previousDate, DateTime t) {
		if (values[t] >= _goInAbove) {
			// value is high enough =: return in.
			_entry = values[t];
			return "";
		} else {
			// value is too low =: remain out.
			return null;
		}
	}

	public override string? IfIn(SortedList<DateTime, double> values, DateTime boughtAt, DateTime prevT, DateTime t) {
		if (values[t] < _entry * _stopPc / 100.0) {
			// value has fallen too low =: go out! But remember to get in above out-value.
			_goInAbove = values[t];
			return "";
		} else {
			// value not fallen =: remain in!
			return null;
		}
	}
}
