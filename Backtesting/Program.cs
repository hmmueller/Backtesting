namespace de.hmmueller.Backtesting;

using System;
using System.Diagnostics;

public partial class Program {
    public static void Main(string[] args) {
        int start = 0;
        if (args[0].EndsWith("debug")) {
            start = 1;
            Debugger.Launch();
        }

        string dataFile = args[start];
        string outFile = dataFile.Replace(".csv", ".txt");
        if (outFile == dataFile) {
            outFile += ".txt";
        }

        //ReadAndRunAndWriteAllToLast(dataFile, For(p => () => new FixedStopReenterAtPreviousExit(p), 100, 95, 90, 85, 80));
        //ReadAndRunAndWriteAllToLast(dataFile, For(p => () => new TrailingLossReenterAtPreviousExit(p), 80, 60, 40, 20));
        ReadAndRunAndWriteSampled(dataFile, outFile);
    }

    public static Func<IStrategy>[] For(Func<double, Func<IStrategy>> create, params double[] pcts) {
        return pcts.Select(p => create(p)).ToArray();
    }

    private static string Yield_pcs((double? In, double Yield) yield)
        => yield.In == null ? "----" : Yield_pc(yield.Yield, yield.In.Value).ToString().PadLeft(4, '_');

    private static int Yield_pc(double yield, double initial)
        => (int)(100.0 * yield / initial);

    private static string RelativeYield_pcs(double yield1, double yield2)
        => RelativeYield_pc(yield1, yield2).ToString().PadLeft(4, '_');

    private static int RelativeYield_pc(double yield1, double yield2)
        => (int)(100.0 * (yield1 - yield2) / (yield2 == 0 ? 1e-6 : Math.Abs(yield2)));

    private static SortedList<DateTime, double> Median(SortedList<DateTime, double> values, TimeSpan dt) {
        SortedList<DateTime, double> result = new();
        foreach (var kvp in values) {
            double[] dValues = values.Where(v => v.Key >= kvp.Key - dt && v.Key <= kvp.Key).Select(v => v.Value).ToArray();
            Array.Sort(dValues);
            result.Add(kvp.Key, dValues[dValues.Length / 2]);
        }

        return result;
    }
}
