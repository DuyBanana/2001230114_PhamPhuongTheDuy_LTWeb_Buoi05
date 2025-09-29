using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb_Tuan05_Bai3.Models
{
    public class SanPham
    {
        public int MaSanPham {  get; set; }
        public string TenSanPham {  set; get; }
        public string DuongDan {  get; set; }
        public float Gia {  get; set; }
        public string MoTa {  get; set; }

        public int MaLoai { get; set; }
    }
}