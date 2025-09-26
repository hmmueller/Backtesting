namespace de.hmmueller.Backtesting;

using System;
using System.Collections.Generic;

public class AlwaysHold : AbstractStrategy {
    public override double MoveToActPlusFeePlusHalfSpread_pc { get; }

    public AlwaysHold(double moveToActPlusFeePlusHalfSpread_pc = 1) {
        MoveToActPlusFeePlusHalfSpread_pc = moveToActPlusFeePlusHalfSpread_pc;
    }

    public override string? IfOut(SortedList<DateTime, double> values, DateTime prevT, DateTime t) => "";
    public override string? IfIn(SortedList<DateTime, double> values, DateTime boughtAt, DateTime prevT, DateTime t) => null;
}
