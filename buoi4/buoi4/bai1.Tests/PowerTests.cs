using NUnit.Framework;
using bai1;

namespace bai1.Tests
{
    [TestFixture]
    public class PowerTests
    {
        [Test]
        public void TC01_NBang0()
        {
            Assert.AreEqual(1.0, MathUtils.Power(5, 0));
        }

        [Test]
        public void TC02_NDuong()
        {
            Assert.AreEqual(8.0, MathUtils.Power(2, 3));
        }

        [Test]
        public void TC03_NAm()
        {
            Assert.AreEqual(0.25, MathUtils.Power(2, -2), 0.0001);
        }

        [Test]
        public void TC04_XBang1()
        {
            Assert.AreEqual(1.0, MathUtils.Power(1, 100));
        }

        [Test]
        public void TC05_XBang0()
        {
            Assert.AreEqual(0.0, MathUtils.Power(0, 3));
        }
    }
}
