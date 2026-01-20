using NUnit.Framework;
using System;
using bai3;

namespace bai3.Tests
{
    [TestFixture]
    public class RadixTests
    {
        [Test]
        public void TC01_Convert10ToBinary()
        {
            var r = new Radix(10);
            Assert.AreEqual("1010", r.ConvertDecimalToAnother(2));
        }

        [Test]
        public void TC02_Convert15ToOctal()
        {
            var r = new Radix(15);
            Assert.AreEqual("17", r.ConvertDecimalToAnother(8));
        }

        [Test]
        public void TC03_Convert255ToHex()
        {
            var r = new Radix(255);
            Assert.AreEqual("FF", r.ConvertDecimalToAnother(16));
        }

        [Test]
        public void TC04_ConvertZero()
        {
            var r = new Radix(0);
            Assert.AreEqual("", r.ConvertDecimalToAnother(2));
        }

        [Test]
        public void TC05_InvalidRadix()
        {
            var r = new Radix(10);
            Assert.Throws<ArgumentException>(() => r.ConvertDecimalToAnother(1));
        }

        [Test]
        public void TC06_NegativeNumber()
        {
            Assert.Throws<ArgumentException>(() => new Radix(-5));
        }
    }
}
