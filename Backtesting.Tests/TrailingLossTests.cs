namespace de.hmmueller.Backtesting.Tests;

using de.hmmueller.Backtesting;

[TestClass]
public sealed class TrailingLossTests {
    private class TrailingLossReenterAtPreviousExitNoFeeOld : TrailingLossReenterAtPreviousExitOld {
        public TrailingLossReenterAtPreviousExitNoFeeOld(double stop_pc) : base(stop_pc) {
        }
        public override double MoveToActPlusFeePlusHalfSpread_pc => 0;
    }

    private class TrailingLossReenterAtPreviousExitNoFee : TrailingLossReenterAtPreviousExit {
        public TrailingLossReenterAtPreviousExitNoFee(SortedList<DateTime, double> watchedValues, double stop_pc) : base(watchedValues, stop_pc) {
        }
        public override double MoveToActPlusFeePlusHalfSpread_pc => 0;
    }

    [TestMethod]
    public void TestOldEqualsNew() {
        using (var tr = new StringReader(@"Datum,Test
       ,     , %peak.1, 1.2000                    , %peak.5, 5.2000
 1.2000, 1000,      a  , go in at 1000             ,        , 
 2.2000, 1200, 120% b , remain in                 ,        , 
 3.2000, 1400, 117% c , remain in                 ,        , 
 5.2000, 1300,  93% c , remain in                 ,      c , go in at 1300
 6.2000, 1100,  79% c , go out +=1100-1000 =: 100 ,  85% c , go out +=1100-1300 =: -200
 7.2000, 1700, 121% d , go in at 1700             , 121% d , go in at 1700
 8.2000, 1900, 112% e , remain in                 , 112% e , remain in
 9.2000, 1800,  95% e , remain in                 ,  95% e , remain in
10.2000, 1600,  84% e , go out +=1600-1700 =: -100,  84% e , go out +=1600-1700 =: -100
11.2000, 1500,  79% e , remain out                ,  79% e , remain out")) {
            SortedList<DateTime, double> values = Backtesting.ReadCSV(tr);
            TestOldEqualsNew(values, 0, 0);
            TestOldEqualsNew(values, 3, -300);
        }
    }

    private static void TestOldEqualsNew(SortedList<DateTime, double> values, int n, double expected) {
        DateTime from = values.Keys.Skip(n).First();
        DateTime to = values.Keys.Last();
        (double? _, double yield) = Backtesting.Evaluate(values, from, to,
            () => new TrailingLossReenterAtPreviousExitNoFeeOld(90));
        Statistics stat = new(values, from, to);
        (double? _, double yield2) = Backtesting.Evaluate(values, from, to,
            () => new TrailingLossReenterAtPreviousExitNoFee(values, 90), stat);
        Assert.AreEqual(expected, yield);
        Assert.AreEqual(expected, yield2);
    }
}
