using NUnit.Framework.Legacy;

namespace HelloWorld.Date;

using NUnit.Framework;
[TestFixture]
public class DateTest
{
    [SetUp]
    public void Setup()
    {
    }

    /*
    [TestCase(aYear: 2012, ExpectedResult = true)]
    [TestCase(aYear: 2007, ExpectedResult = false)]
    public bool TestIsLead(int aYear)
    {
        var date = new Date(aDay: 1, aMonth: 1, aYear);
        return date.IsLeap();
    }
    */
    
    [Test]
    public void TestDateNormalCase()
    {
        Assert.That(Date.IsLeap(4),  Is.True);
    }

    [Test]
    public void TestDateNormalCase2()
    {
        Assert.That(Date.IsLeap(5), Is.False);
    }
    
    [Test]
    public void TestDateEdgeCase()
    {
        Assert.That(Date.IsLeap(400), Is.True);
    }
    
    [Test]
    public void TestDateEdgeCase2()
    {
        Assert.That(Date.IsLeap(500), Is.False);
    }

    [Test]
    public void TestDateEdgeCase3()
    {
        Assert.That(Date.IsLeap(0), Is.True);
    }
    
    [Test]
    public void TestDateNormalCase3()
    {
        Assert.That(Date.IsLeap(504), Is.True);
    }
    /*
    [Test]
    public void TestEdgeMaxCase()
    {
        Assert.Throws<OverflowException>(() =>
        {
            Math.Add(int.MaxValue, 2);
        });
    }
    */
}