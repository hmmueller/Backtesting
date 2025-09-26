namespace de.hmmueller.Backtesting.Tests;

using de.hmmueller.Backtesting;

[TestClass]
public sealed class ReadCSVTests {
    [TestMethod]
    public void TestMonthDotYearCommaSeparated() {
        using (var tr = new StringReader(@"Datum,MSCI World
12.1978,10000
 1.1979,10398.930905250509
02.1979,10248.849017195265")) {
            SortedList<DateTime, double> values = Backtesting.ReadCSV(tr);
            Assert.AreEqual(3, values.Count);
            Assert.AreEqual(10398.93, values[new DateTime(1979, 1, 15)], 0.01);
        }
    }

    [TestMethod]
    public void TestAmericanDateSemicolonSeparated() {
        using (var tr = new StringReader(@"Datum,MSCI World
Sep 8, 2025;4,188.70;4,211.10;4,188.20;4,204.40;4,204.40
Sep 5, 2025;4,193.00;4,218.50;4,171.20;4,191.20;4,191.20")) {
            SortedList<DateTime, double> values = Backtesting.ReadCSV(tr);
            Assert.AreEqual(2, values.Count);
            Assert.AreEqual(4193, values[new DateTime(2025, 9, 5)], 0.01);
        }
    }

    [TestMethod]
    public void TestINGCSV() {
        using (var tr = new StringReader(@"sep=;
Zeit;Invesco MSCI World UCITS ETF (EUR)
23.09.2020 00:00:00;57,32
24.09.2020 00:00:00;57,51
25.09.2020 00:00:00;58,01")) {
            SortedList<DateTime, double> values = Backtesting.ReadCSV(tr);
            Assert.AreEqual(3, values.Count);
            Assert.AreEqual(57.51, values[new DateTime(2020, 9, 24)], 0.01);
        }
    }
}
