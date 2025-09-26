namespace de.hmmueller.Backtesting;

using ScottPlot;
using System;
using System.Text;

public partial class Program {
    #region Sampled

    private static void ReadAndRunAndWriteSampled(string dataFile, string outFile) {
        ReadAndRunAndWriteSampled(dataFile, outFile, TimeSpan.FromDays(182), n: 3, [
            watched => new LimitedLossExitAtPeakMinusVarianceEnterAtExitPlusVarianceDt(watched, TimeSpan.FromDays(91),
            
            fGainGreed: 0.5, // Bemessung ist Mitte zwischen Einstieg und Höchststand
            vfExit: -3, // Exit bei Höchststand - 2*Stddev ("Volatilität" für 182 Tage)
            
            mfEnter: -1, // Wiedereinstieg um Spesen/Spread niedriger
            vfEnter: 0, vfEnterDt: 0) // Stddev irrelevant für Wiedereinstieg            
        ]);
    }

    private static readonly MarkerShape[] _markers = [
        MarkerShape.OpenCircleWithCross,
        MarkerShape.FilledCircle,
        MarkerShape.FilledSquare,
        MarkerShape.FilledTriangleUp,
        MarkerShape.FilledTriangleDown,
        MarkerShape.FilledDiamond,
        MarkerShape.OpenDiamond,
        MarkerShape.Cross
    ];

    private class LimitedLossExitAtPeakMinusVarianceEnterAtExitPlusVarianceDt : AbstractLimitedLoss {
        private readonly double _vfExit;
        private readonly double _fGainGreed;
        private readonly double _mfEnter;
        private readonly double _vfEnter;
        private readonly double _vfEnterDt;

        public LimitedLossExitAtPeakMinusVarianceEnterAtExitPlusVarianceDt(
            SortedList<DateTime, double> watched, TimeSpan dtPeakAvgStddev, double vfExit, double fGainGreed, double mfEnter, double vfEnter, double vfEnterDt)
            : base(watched, dtPeakAvgStddev) {
            _vfExit = vfExit;
            _fGainGreed = fGainGreed;
            _mfEnter = mfEnter;
            _vfEnter = vfEnter;
            _vfEnterDt = vfEnterDt;
        }

        protected override string? Exit(SortedList<DateTime, double> watchedValues, double peak, DateTime lastEntry, double avg, double stddev, DateTime t) {
            double gain = peak - watchedValues[lastEntry];
            return watchedValues[t] < watchedValues[lastEntry] 
                                      + gain * _fGainGreed // _fGainGreed = 0: Stop-Loss; _fGainGreed = 1: Trailing-Loss
                                      + stddev * _vfExit ? $"^{peak:0.0} µ{avg:0.0} ~{stddev:0.0}" : null;
        }

        protected override string? Reenter(SortedList<DateTime, double> watchedValues, DateTime lastExit, double avg, double stddev, DateTime t) {
            return 
                false && Exit(watchedValues, avg + stddev /* just a guess */, t /* would I exit NOW? */, avg, stddev, t) != null 
                ? null
                  // (A) Entry at exit
                  : watchedValues[t] >= watchedValues[lastExit] * (1 + _mfEnter * MoveToActPlusFeePlusHalfSpread_pc / 100)
                                          + stddev * _vfEnter
                                          + stddev * _vfEnterDt * (t - lastExit).TotalDays
                  // (B) Entry at average
                  //: watchedValues[t] >= avg * (1 + _mfEnter * MoveToActPlusFeePlusHalfSpread_pc / 100)
                  //                      + stddev * _vfEnter
                  //                      + stddev * _vfEnterDt * (t - lastExit).TotalDays
                  // (C) Random entry ("neues Spiel, neues Glück")
                  //: t - lastExit > TimeSpan.FromDays(30)
                  ? $""
                  : null;
        }
    }

    public static void ReadAndRunAndWriteSampled(string dataName, string outputName, TimeSpan delay, int n,
        params Func<SortedList<DateTime, double>, IStrategy>[] tests) {
        SortedList<DateTime, double> values;
        using (TextReader tr = new StreamReader(dataName)) {
            values = Backtesting.ReadCSV(tr);
        }

        int m = values.Count() / n;
        DateTime startAt = values.Keys.First() + delay;
        DateTime[] samples = [
            ..values.Keys
                    .Where(k => k >= startAt)
                    .Select((k, i) => (k, i))
                    .Where(ki => ki.i / m * m == ki.i)
                    .Select(ki => ki.k), 
            values.Keys.Last()];

        values = Median(values, TimeSpan.FromDays(14));

        Dictionary<(DateTime From, DateTime To), string> result = new();
        int lg = 0;
        foreach (var from in samples) {
            foreach (var to in samples.Where(to => to > from)) {
                Statistics stats = new(values, from, to);

                int msIndex = 0;

                (double? FirstIn, double Yield) holdYield =
                    Backtesting.Evaluate(values, from, to, () => new AlwaysHold(), stats, _markers[msIndex]);

                List<(double? FirstIn, double Yield)> testYields = new();
                foreach (var t in tests) {
                    msIndex = (msIndex + 1) % _markers.Length;
                    testYields.Add(Backtesting.Evaluate(values, from, to, () => t(values), stats, _markers[msIndex]));
                }
                stats.WritePngPlotAndHistory(outputName.Replace(".txt", ""));

                StringBuilder sb = new();
                sb.Append(Yield_pcs(holdYield));
                foreach (var t in testYields) {
                    sb.Append('|');
                    sb.Append(Yield_pcs(t));
                    sb.Append(':');
                    sb.Append(RelativeYield_pcs(t.Yield, holdYield.Yield));
                }
                string s = sb.ToString();
                result[(from, to)] = s;
                lg = Math.Max(lg, s.Length);

                Console.Error.Write('.');
            }
            Console.Error.WriteLine();
        }

        lg++;

        using (TextWriter sw = new StreamWriter(outputName)) {
            sw.Write("".PadLeft(lg));
            foreach (var to in samples) {
                sw.Write(to.ToString("yyMMdd   ").PadLeft(lg));
            }
            sw.WriteLine();
            foreach (var from in samples) {
                Console.Error.Write('>');
                sw.Write(from.ToString("yyMMdd   ").PadLeft(lg));
                foreach (var to in samples) {
                    sw.Write((result.TryGetValue((from, to), out string? s) ? s : "").PadLeft(lg));
                }
                sw.WriteLine();
            }
        }
    }

    #endregion Sampled
}
