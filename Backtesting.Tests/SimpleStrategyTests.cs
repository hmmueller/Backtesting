namespace de.hmmueller.Backtesting.Tests;

using de.hmmueller.Backtesting;

[TestClass]
public sealed class SimpleStrategyTests {
    private class ExitOnFallReturnOnExitStrategy : AbstractStrategy {
        private double _goInAbove = 0;

        public override double MoveToActPlusFeePlusHalfSpread_pc => 0;

        public override string? IfOut(SortedList<DateTime, double> values, DateTime prevT, DateTime t) {
            if (values[t] >= _goInAbove) {
                // value is high enough =: return in.
                return "";
            } else {
                // value is too low =: remain out.
                return null;
            }
        }

        public override string? IfIn(SortedList<DateTime, double> values, DateTime boughtAt, DateTime prevT, DateTime t) {
            if (values[t] < values[prevT]) {
                // value has fallen =: go out! But remember to get in above out-value.
                _goInAbove = values[t];
                return "";
            } else {
                // value not fallen =: remain in!
                return null;
            }
        }
    }

    [TestMethod]
    public void TestExitOnFallOneCycleInAtEnd() {
        using (var tr = new StringReader(@"Datum,Test
       ,    , 1.2000       , 3.2000
 1.2000,1000, go in at 1000, 
 2.2000,1200, remain in    , 
 3.2000,1400, remain in    , go in at 1400")) {

            // -> +=1400-1000 =: 400 , +=1400-1400 =: 0")) {

            SortedList<DateTime, double> values = Backtesting.ReadCSV(tr);
            SortedList<DateTime, double> result = Program.EvaluateAllToLast(values, values.Keys, () => new ExitOnFallReturnOnExitStrategy());

            Assert.AreEqual(400, result[new DateTime(2000, 1, 15)]);
            Assert.AreEqual(0, result[new DateTime(2000, 3, 15)]);
        }
    }

    [TestMethod]
    public void TestExitOnFallOneCycleOutAtEnd() {
        using (var tr = new StringReader(@"Datum,Test
       ,    , 1.2000                       , 3.2000
 1.2000,1000, go in at 1000                , 
 2.2000,1200, remain in                    , 
 3.2000,1400, remain in                    , go in at 1400
 5.2000,1100, go out -> +=1100-1000 =: 100 , go out -> +=1100-1400 =: -300")) {

            SortedList<DateTime, double> values = Backtesting.ReadCSV(tr);
            SortedList<DateTime, double> result = Program.EvaluateAllToLast(values, values.Keys, () => new ExitOnFallReturnOnExitStrategy());

            Assert.AreEqual(100, result[new DateTime(2000, 1, 15)]);
            Assert.AreEqual(-300, result[new DateTime(2000, 3, 15)]);
        }
    }

    [TestMethod]
    public void TestExitOnFallMoreCycles() {
        using (var tr = new StringReader(@"Datum,Test
       ,    , 1.2000                   , 2.2000                   , 3.2000
 1.2000,1000, go in at 1000            , --                       , --
 2.2000,1200, remain in                , go in at 1200            , --
 3.2000,1400, remain in                , remain in                , go in at 1400
 5.2000,1300, go out +=1300-1000 =: 300, go out +=1300-1200 =: 100, go out -> +=1300-1400 =: -100 
 6.2000,1100, remain out               , remain out               , remain out
 7.2000,1700, go in at 1700            , go in at 1700            , go in at 1700
 8.2000,1900, remain in                , remain in                , remain in
 9.2000,1800, go out +=1800-1700 =: 400, go out +=1800-1700 =: 200, go out +=1800-1700 =: 0
10.2000,1600, remain out               , remain out               , remain out")) {
            SortedList<DateTime, double> values = Backtesting.ReadCSV(tr);
            SortedList<DateTime, double> result = Program.EvaluateAllToLast(values, values.Keys, () => new ExitOnFallReturnOnExitStrategy());

            Assert.AreEqual(400, result[new DateTime(2000, 1, 15)]);
            Assert.AreEqual(200, result[new DateTime(2000, 2, 15)]);
            Assert.AreEqual(0, result[new DateTime(2000, 3, 15)]);
            Assert.AreEqual(-200, result[new DateTime(2000, 9, 15)]);
        }
    }

    [TestMethod]
    public void TestHold() {
        using (var tr = new StringReader(@"Datum,Test
 1.2000,1000
 2.2000,1200
 3.2000,1400
 5.2000,1300 
 6.2000,1100
 7.2000,1700
 8.2000,1900
 9.2000,1800
10.2000,1600")) {
            SortedList<DateTime, double> values = Backtesting.ReadCSV(tr);
            SortedList<DateTime, double> result = Program.EvaluateAllToLast(values, values.Keys, () => new AlwaysHold(0));

            foreach (var t in result.Keys) {
                Assert.AreEqual(1600 - values[t], result[t]);
            }
        }
    }
}
