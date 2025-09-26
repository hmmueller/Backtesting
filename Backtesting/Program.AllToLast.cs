namespace de.hmmueller.Backtesting;

using System;

public partial class Program {
    #region AllToLast

    public static void ReadAndRunAndWriteAllToLast(string dataName, params Func<IStrategy>[] tests) {
        SortedList<DateTime, double> values;
        using (TextReader tr = new StreamReader(dataName)) {
            values = Backtesting.ReadCSV(tr);
        }
        SortedList<DateTime, double> holdYield =
            EvaluateAllToLast(values, values.Keys, () => new AlwaysHold());
        SortedList<DateTime, double>[] testYields =
            tests.Select(s => EvaluateAllToLast(values, values.Keys, s)).ToArray();

        WriteAllToLastCSV(tests, values, holdYield, testYields);
    }

    public static SortedList<DateTime, double> EvaluateAllToLast(SortedList<DateTime, double> values,
    IEnumerable<DateTime> froms, Func<IStrategy> create) {
        SortedList<DateTime, double> result = new();
        DateTime last = values.Keys.Last();
        foreach (var start in froms) {
            result[start] = Backtesting.Evaluate(values, start, last, create).Yield;
        }
        return result;
    }

    private static void WriteAllToLastCSV(Func<IStrategy>[] tests, SortedList<DateTime, double> values,
                                 SortedList<DateTime, double> holdYield,
                                 SortedList<DateTime, double>[] testYields) {
        // Started at, value, %yield of AlwaysHold
        string header = "    Date,      IX,       %B&H";
        string fmt = "{0},{1,8},   {2,5}";
        List<Func<DateTime, object>> shownValues = [d => d, d => (int)values[d], d => Yield_pc(holdYield[d], values[d])];
        int i = 0;
        foreach (var s in tests) {
            // %yield, %diff to AlwaysHold
            header += $",   %[{i}] , Δ%B&H";
            fmt += $",   {{{2 * i + 3},5}},{{{2 * i + 4},5}}";
            SortedList<DateTime, double> testYield = testYields[i];
            shownValues.Add(d => Yield_pc(testYield[d], values[d]));
            shownValues.Add(d => RelativeYield_pc(testYield[d], holdYield[d]));
            i++;
        }

        using (TextWriter tw = Console.Out) {
            tw.WriteLine(header);
            foreach (DateTime t in values.Keys) {
                var a = shownValues.Select(f => f(t)).ToArray();
                tw.WriteLine(fmt, a);
            }
            tw.WriteLine(header);
        }
    }

    #endregion AllToLast
}
