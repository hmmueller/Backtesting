namespace de.hmmueller.Backtesting;

using ScottPlot;
using ScottPlot.Plottables;
using System;

public class Statistics {
    private readonly SortedList<DateTime, double> _values;
    private readonly DateTime _start;
    private readonly DateTime _end;

    private readonly Dictionary<(bool In, MarkerShape Marker),
                                SortedList<DateTime, (double Value, double Delta, string More)>> _history = new();
    private readonly List<(DateTime From, double FromValue, DateTime To, double ToValue, Color Color, MarkerShape Shape)> _lines = new();
    private readonly Dictionary<MarkerShape, double> _yield = new();

    public Statistics(SortedList<DateTime, double> values, DateTime start, DateTime end) {
        _values = values;
        _start = start;
        _end = end;
    }

    public void AddLine(DateTime from, double fromValue, DateTime to, double toValue, System.Drawing.Color color, MarkerShape shape) {
        _lines.Add((from, fromValue, to, toValue, Color.FromColor(color), shape));
    }

    private SortedList<DateTime, (double Value, double Delta, string More)> History(bool @in, MarkerShape marker)
        => _history.TryGetValue((@in, marker), out var result) ? result : _history[(@in, marker)] = new();

    public void RecordIn(DateTime t, double value, double delta, MarkerShape marker, string more = "") {
        History(true, marker)[t] = (value, delta, more);
    }

    public void RecordOut(DateTime t, double value, double delta, MarkerShape marker, string more = "") {
        History(false, marker)[t] = (value, delta, more);
    }

    public void RecordYield(MarkerShape markerShape, double? firstIn, double yield) {
        _yield[markerShape] = yield;
    }

    ////public int Count(DateTime from, DateTime to, bool? inOrOut) {
    ////    return History.Count(kvp => kvp.Key >= from && kvp.Key <= to && (inOrOut == null || kvp.Value.In == inOrOut.Value));
    ////}

    ////public override string ToString() {
    ////    StringBuilder sb = new();
    ////    foreach (var kvp in _values) {
    ////        string act = History.TryGetValue(kvp.Key, out var hist) ? $" {(hist.In ? "I" : "O")}  @ {hist.Value,6}" : "";
    ////        sb.AppendLine($"{kvp.Key}: {kvp.Value,6}{act}");
    ////    }
    ////    return sb.ToString();
    ////}

    public Plot CreatePlot() {
        Plot result = new();
        {
            DateTime[] dates = _values.Keys.ToArray();
            double[] values = _values.Values.ToArray();
            (double min, double max) = (values.Min(), values.Max());
            result.Add.ScatterLine(new DateTime[] { _start, _start }, [min, max], Color.FromColor(System.Drawing.Color.Black));
            result.Add.ScatterLine(new DateTime[] { _end, _end }, [min, max], Color.FromColor(System.Drawing.Color.Black));
            Scatter scValues = result.Add.Scatter(dates, values);
            scValues.Color = Colors.Blue;
            scValues.MarkerSize = 5;
            result.Axes.DateTimeTicksBottom();
        }
        foreach (var kvp in _history) {
            DateTime[] dates = kvp.Value.Keys.ToArray();
            double[] values = kvp.Value.Values.Select(vd => vd.Value).ToArray();
            Scatter scatter = result.Add.ScatterPoints(dates, values);
            scatter.Color = kvp.Key.In ? Colors.Green : Colors.Red;
            scatter.MarkerShape = kvp.Key.Marker;
            scatter.MarkerSize = 10;
            if (!kvp.Key.In) {
                scatter.LegendText = _yield[kvp.Key.Marker].ToString("0.00");
            }
        }
        foreach (var line in _lines) {
            Scatter scLine = result.Add.ScatterLine(new DateTime[] { line.From, line.To }, [line.FromValue, line.ToValue]);
            scLine.MarkerSize = 1;
            scLine.MarkerShape = line.Shape;
            scLine.Color = line.Color;
        }
        result.ShowLegend();
        return result;
    }

    public void WritePngPlotAndHistory(string basePath) {
        Directory.CreateDirectory(basePath);
        var baseName = $"{_start:yyMMdd}_{_end:yyMMdd}";
        CreatePlot().SavePng(Path.Combine(basePath, baseName + ".png"), 1000, 600);

        using (var sw = new StreamWriter(Path.Combine(basePath, baseName + ".txt"))) {
            foreach (var m in _yield.Keys) {
                SortedList<DateTime, string> h = new(
                    _history[(true, m)].Select(kvp => (T: kvp.Key, S: $"I {kvp.Value.Value:###0.0} {kvp.Value.Delta:###0.0} {kvp.Value.More}"))
                    .Concat(_history[(false, m)].Select(kvp => (T: kvp.Key, S: $"O {kvp.Value.Value:###0.0} {kvp.Value.Delta:###0.0} {kvp.Value.More}")))
                    .ToDictionary(ts => ts.T, ts => ts.S));
                sw.WriteLine(m);
                foreach (var kvp in h) {
                    sw.WriteLine($"{kvp.Key:dd.MM.yyyy} {kvp.Value}");
                }
                sw.WriteLine();
            }
        }
    }
}
