using NUnit.Framework;
using System;
using bai4;

namespace bai4.Tests
{
    [TestFixture]
    public class HinhChuNhatTests
    {
        [Test]
        public void TC01_TinhDienTich()
        {
            var rect = new HinhChuNhat(
                new Diem(0, 10),
                new Diem(5, 0)
            );
            Assert.AreEqual(50, rect.DienTich());
        }

        [Test]
        public void TC02_HaiHinhGiaoNhau()
        {
            var r1 = new HinhChuNhat(new Diem(0, 10), new Diem(5, 0));
            var r2 = new HinhChuNhat(new Diem(3, 8), new Diem(7, 2));
            Assert.IsTrue(r1.GiaoNhau(r2));
        }

        [Test]
        public void TC03_HaiHinhKhongGiaoNhau()
        {
            var r1 = new HinhChuNhat(new Diem(0, 10), new Diem(5, 0));
            var r2 = new HinhChuNhat(new Diem(6, 8), new Diem(9, 2));
            Assert.IsFalse(r1.GiaoNhau(r2));
        }

        [Test]
        public void TC04_HaiHinhChamCanh()
        {
            var r1 = new HinhChuNhat(new Diem(0, 10), new Diem(5, 0));
            var r2 = new HinhChuNhat(new Diem(5, 8), new Diem(9, 2));
            Assert.IsFalse(r1.GiaoNhau(r2));
        }

        [Test]
        public void TC05_HinhKhongHopLe()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                new HinhChuNhat(
                    new Diem(5, 5),
                    new Diem(2, 8)
                );
            });
        }
    }
}
