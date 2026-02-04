using NUnit.Framework.Legacy;

namespace HelloWorld.Math;

    using NUnit.Framework;
    [TestFixture]
    public class MathTest
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void TestAddNormalCase()
        {
            Assert.That(Math.Add(1,1),  Is.EqualTo(2));
        }

        [Test]
        public void TestAddNegativeCase()
        {
            Assert.That(Math.Add(-1, -1), Is.EqualTo(-2));
        }

        [Test]
        public void TestAddZeroCase()
        {
            Assert.That(Math.Add(0, 5), Is.EqualTo(5));
        }

        [Test]
        public void TestEdgeMaxCase()
        {
            Assert.Throws<OverflowException>(() =>
            {
                Math.Add(int.MaxValue, 2);
            });
        }
        
    }

