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

    [Test]
    public void TestDateNormalCase()
    {
        Assert.That(Date.IsLeap(4),  Is.True);
    }

    [Test]
    public void TestDateNegativeCase()
    {
        Assert.That(Date.IsLeap(5), Is.False);
    }
    
    [Test]
    public void TestDatePositiveCase2()
    {
        Assert.That(Date.IsLeap(400), Is.True);
    }
    
    [Test]
    public void TestDateNegativeCase2()
    {
        Assert.That(Date.IsLeap(500), Is.False);
    }

    [Test]
    public void TestDateZeroCase()
    {
        Assert.That(Date.IsLeap(0), Is.True);
    }
    
    [Test]
    public void TestDatePositiveCase3()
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