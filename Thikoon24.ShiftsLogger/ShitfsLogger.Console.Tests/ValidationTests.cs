using ShitfsLogger.Console.Helpers;

namespace ShitfsLogger.Console.Tests;

[TestClass]
public class ValidationTests
{
    [TestMethod]
    [DataRow("Alice")]
    [DataRow("Alice Smith")]
    [DataRow("José")]
    public void IsNameValid_AcceptsLettersAndSpaces(string input)
    {
        Assert.IsTrue(Validation.IsNameValid(input));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("Alice123")]
    [DataRow("Anne-Marie")]
    [DataRow("Alice!")]
    public void IsNameValid_RejectsInvalidNames(string input)
    {
        Assert.IsFalse(Validation.IsNameValid(input));
    }

    [TestMethod]
    public void IsNameValid_RejectsNull()
    {
        Assert.IsFalse(Validation.IsNameValid(null!));
    }

    [TestMethod]
    [DataRow("01-01")]
    [DataRow("31-12")]
    public void IsDateValid_AcceptsValidDateFormat(string input)
    {
        Assert.IsTrue(Validation.IsDateValid(input));
    }

    [TestMethod]
    [DataRow("1-1")]
    [DataRow("32-01")]
    [DataRow("31-04")]
    [DataRow("29-02")]
    [DataRow("2026-12")]
    [DataRow("")]
    public void IsDateValid_RejectsInvalidDateFormat(string input)
    {
        Assert.IsFalse(Validation.IsDateValid(input));
    }

    [TestMethod]
    [DataRow("00:00")]
    [DataRow("12:30")]
    [DataRow("23:59")]
    public void IsTimeValid_AcceptsValidTimeFormat(string input)
    {
        Assert.IsTrue(Validation.IsTimeValid(input));
    }

    [TestMethod]
    [DataRow("24:00")]
    [DataRow("12:60")]
    [DataRow("9:30")]
    [DataRow("")]
    public void IsTimeValid_RejectsInvalidTimeFormat(string input)
    {
        Assert.IsFalse(Validation.IsTimeValid(input));
    }

    [TestMethod]
    [DataRow("18-12", "09:30", true)]
    [DataRow("32-12", "09:30", false)]
    [DataRow("18-12", "24:30", false)]
    [DataRow("", "09:30", false)]
    [DataRow("18-12", "", false)]
    public void IsDateTimeValid_RequiresValidDateAndTime(string date, string time, bool expected)
    {
        Assert.AreEqual(expected, Validation.IsDateTimeValid(date, time));
    }
}
