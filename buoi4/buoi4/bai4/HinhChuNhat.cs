using System;

namespace bai4
{
    public class HinhChuNhat
    {
        public Diem TopLeft { get; set; }
        public Diem BottomRight { get; set; }

        public HinhChuNhat(Diem topLeft, Diem bottomRight)
        {
            if (topLeft.X >= bottomRight.X || topLeft.Y <= bottomRight.Y)
                throw new ArgumentException("Invalid Rectangle");

            TopLeft = topLeft;
            BottomRight = bottomRight;
        }

        public double DienTich()
        {
            double width = BottomRight.X - TopLeft.X;
            double height = TopLeft.Y - BottomRight.Y;
            return width * height;
        }

        public bool GiaoNhau(HinhChuNhat other)
        {
            // Không giao nhau nếu 1 hình nằm hoàn toàn trái/phải/trên/dưới
            if (this.BottomRight.X <= other.TopLeft.X ||
                this.TopLeft.X >= other.BottomRight.X ||
                this.BottomRight.Y >= other.TopLeft.Y ||
                this.TopLeft.Y <= other.BottomRight.Y)
                return false;

            return true;
        }
    }
}
