using NUnit.Framework;
using System;
using System.Collections.Generic;
using bai2;

namespace bai2.Tests
{
    [TestFixture]
    public class PolynomialTests
    {
        [Test]
        public void TC01_TinhDaThucBac2()
        {
            var p = new Polynomial(2, new List<int> { 1, 2, 3 });
            Assert.AreEqual(17, p.Cal(2));
        }

        [Test]
        public void TC02_DaThucBac0()
        {
            var p = new Polynomial(0, new List<int> { 10 });
            Assert.AreEqual(10, p.Cal(5));
        }

        [Test]
        public void TC03_HeSoAm()
        {
            var p = new Polynomial(1, new List<int> { 5, -2 });
            Assert.AreEqual(-1, p.Cal(3));
        }

        [Test]
        public void TC04_NAm_ThrowException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                new Polynomial(-1, new List<int> { 1 });
            });
        }

        [Test]
        public void TC05_ThieuHeSo_ThrowException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                new Polynomial(2, new List<int> { 1, 2 });
            });
        }

        [Test]
        public void TC06_ThuaHeSo_ThrowException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                new Polynomial(1, new List<int> { 1, 2, 3 });
            });
        }
    }
}
