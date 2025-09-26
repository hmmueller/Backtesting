namespace de.hmmueller.Backtesting;

using ScottPlot;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

public static class Backtesting {
    private static Dictionary<string, int> MonthNr = new() { { "Jan", 1 }, { "Feb", 2 }, { "Mar", 3 }, { "Apr", 4 },
    { "May", 5 }, { "Jun", 6 }, { "Jul", 7 }, { "Aug", 8 }, { "Sep", 9 }, { "Oct", 10 }, { "Nov", 11 }, { "Dec", 12 }, };

    public static SortedList<DateTime, double> ReadCSV(TextReader tr) {
        DateTime StringToDate(string s) {
            Match m = Regex.Match(s, @"^\s*([0-9]{1,2})\.([0-9]{1,2})\.([12][0-9][0-9][0-9])");
            if (m.Success) {
                return new(int.Parse(m.Groups[3].Value), int.Parse(m.Groups[2].Value), int.Parse(m.Groups[1].Value));
            }
            m = Regex.Match(s, @"^\s*([A-Z][a-z][a-z]) ([0-9]+), ([12][0-9][0-9][0-9])\s*$");
            if (m.Success) {
                return new(int.Parse(m.Groups[3].Value), MonthNr[m.Groups[1].Value], int.Parse(m.Groups[2].Value));
            }
            m = Regex.Match(s, @"^\s*([0-9]{1,2})\.([0-9]{4})\s*$");
            if (m.Success) {
                return new(int.Parse(m.Groups[2].Value), int.Parse(m.Groups[1].Value), 15);
            }
            throw new NotSupportedException($"Date format '{s}' not supported");
        }

        SortedList<DateTime, double> result = new();
        int rowNo = 0;
        char sep = ';';

        for (string? row = tr.ReadLine(); row != null; row = tr.ReadLine()) {
            void AddRow(string[] fields) {
                try {
                    result.Add(StringToDate(fields[0]), double.Parse(
                        fields[1].Replace(",", fields[1].Contains('.') ? "" : "."), CultureInfo.InvariantCulture));
                } catch (FormatException ex) {
                    Console.Error.WriteLine($"Skipped row {rowNo} '{row}': Parse exception {ex.Message}");
                }
            }

            rowNo++;
            if (row.StartsWith("sep=")) {
                sep = row[4];
            } else if (row.StartsWith("Zeit")) {
                // Ignore in ING CSVs
            } else if (row.Contains(sep)) {
                string[] fields = row!.Split(sep, StringSplitOptions.TrimEntries);
                AddRow(fields);
            } else if (!row.Contains(sep) && row.Contains(',')) {
                string[] fields = row!.Split(',', StringSplitOptions.TrimEntries);
                if (fields[0].Contains('.')) {
                    AddRow(fields);
                } else {
                    Console.Error.WriteLine($"Ignored row {rowNo} '{row}': No . in first col");
                }
            } else {
                Console.Error.WriteLine($"Ignored row {rowNo} '{row}': No . in row");
            }
        }
        return result;
    }

    ////public static SortedList<(DateTime From, DateTime To), (double? FirstIn, double Yield)> Evaluate(SortedList<DateTime, double> values,
    ////    IEnumerable<DateTime> froms, IEnumerable<DateTime> tos, Func<IStrategy> create) {
    ////    SortedList<(DateTime From, DateTime To), double> result = new();
    ////    foreach (var start in froms) {
    ////        foreach (var end in tos.Where(end => end > start)) {
    ////            result[(start, end)] = Evaluate(values, start, end, create);
    ////        }
    ////    }
    ////    return result;
    ////}

    public static (double? FirstIn, double Yield) Evaluate(SortedList<DateTime, double> values, DateTime start,
        DateTime end, Func<IStrategy> create, Statistics? stats = null, MarkerShape markerShape = MarkerShape.FilledCircle) {

        IStrategy strat = create();
        if (stats != null) {
            strat.AddLinesTo(values, stats, markerShape);
        }

        DateTime? boughtAt = null;
        DateTime? firstInT = null;
        double yield = 0;

        void GoOut(DateTime t, double value, string changeStateInfo) {
            double delta = value * (1 - strat.MoveToActPlusFeePlusHalfSpread_pc / 100) - values[boughtAt.Value];
            yield += delta;
            stats?.RecordOut(t, value, delta, markerShape, changeStateInfo);
            boughtAt = null;
        }

        void GoIn(DateTime t, double value, string changeStateInfo) {
            double delta = -value * strat.MoveToActPlusFeePlusHalfSpread_pc / 100;
            yield += delta;
            stats?.RecordIn(t, value, delta, markerShape, changeStateInfo);
            boughtAt = t;
        }

        DateTime prevT = start;
        foreach (var t in values.Keys.Where(k => k >= start && k < end)) {
            string? changeStateInfo = boughtAt.HasValue
                ? strat.IfIn(values, boughtAt.Value, prevT, t)
                : strat.IfOut(values, prevT, t);

            if (changeStateInfo != null) {
                if (boughtAt.HasValue) {
                    GoOut(t, values[t], changeStateInfo);
                } else {
                    GoIn(t, values[t], changeStateInfo);
                    firstInT ??= t;
                } 
            }
            prevT = t;
        }
        if (boughtAt.HasValue) { // still in? go out!
            GoOut(end, values[end], "Close");
        }
        double? firstInValue = firstInT.HasValue ? values[firstInT.Value] : null;
        stats?.RecordYield(markerShape, firstInValue, yield);
        return (firstInValue, yield);
    }

    //public static int? FindIndexBefore(SortedList<DateTime, double> list, DateTime t) {
    //    IList<DateTime> keys = list.Keys;
    //    int index = BinarySearch(keys, t, (t1, t2) => t1.CompareTo(t2));

    //    if (index >= 0) {
    //        // Exact match found — look at previous index
    //        return index > 0 ? index - 1 : null;
    //    } else {
    //        // No exact match; ~index is the insertion point
    //        int insertionPoint = ~index;
    //        return insertionPoint > 0 ? insertionPoint - 1 : null;
    //    }
    //}

    //private static int BinarySearch<TItem>(IList<TItem> list,
    //TItem value, Func<TItem, TItem, int> comparer) {
    //    if (list == null) {
    //        throw new ArgumentNullException("list");
    //    }
    //    if (comparer == null) {
    //        throw new ArgumentNullException("comparer");
    //    }

    //    int lower = 0;
    //    int upper = list.Count - 1;

    //    while (lower <= upper) {
    //        int middle = lower + (upper - lower) / 2;
    //        int comparisonResult = comparer(value, list[middle]);
    //        if (comparisonResult < 0) {
    //            upper = middle - 1;
    //        } else if (comparisonResult > 0) {
    //            lower = middle + 1;
    //        } else {
    //            return middle;
    //        }
    //    }

    //    return ~lower;
    //}

    public static SortedList<DateTime, double> WeeksFrom(DateTime t, double[] values) {
        SortedList<DateTime, double> result = new();
        foreach (var v in values) {
            result.Add(t, v);
            t = t.AddDays(7);
        }
        return result;
    }
}
