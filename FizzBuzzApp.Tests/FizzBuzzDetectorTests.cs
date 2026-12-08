using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class FizzBuzzDetectorTests
{
    FizzBuzzDetector detector = new FizzBuzzDetector();

    [TestMethod]
    public void ExampleTest()
    {
        string input = "Mary had a little lamb\n" +
            "Little lamb, little lamb\n" +
            "Mary had a little lamb\n" +
            "It's fleece was white as snow";
        string expected = "Mary had Fizz little Buzz\n" +
            "Fizz lamb, little Fizz\n" +
            "Buzz had Fizz little lamb\n" +
            "FizzBuzz fleece was Fizz as Buzz";

        FizzBuzzResult result = detector.GetOverlappings(input);

        Assert.AreEqual(expected, result.outputString);
        Assert.AreEqual(9, result.count);
    }

    [TestMethod]
    public void NullTest()
    {
        Assert.ThrowsException<ArgumentNullException>(() => detector.GetOverlappings(null));
    }

    [TestMethod]
    public void TooShortTest()
    {
        Assert.ThrowsException<ArgumentException>(() => detector.GetOverlappings("a b c"));
    }

    [TestMethod]
    public void TooLongTest()
    {
        string input = new string('a', 101);
        Assert.ThrowsException<ArgumentException>(() => detector.GetOverlappings(input));
    }

    [TestMethod]
    public void FiveWordsTest()
    {
        FizzBuzzResult result = detector.GetOverlappings("one two three four five");

        Assert.AreEqual("one two Fizz four Buzz", result.outputString);
        Assert.AreEqual(2, result.count);
    }

    [TestMethod]
    public void SymbolsTest()
    {
        FizzBuzzResult result = detector.GetOverlappings("a - b - c - d");

        Assert.AreEqual("a - b - Fizz - d", result.outputString);
        Assert.AreEqual(1, result.count);
    }
}