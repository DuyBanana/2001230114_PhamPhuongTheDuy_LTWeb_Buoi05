using LTWeb_Tuan05_Bai3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb_Tuan05_Bai3.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        DuLieu csdl = new DuLieu();
        public ActionResult HienThiLoaiSanPham()
        {
            List<LoaiSanPham> ds = csdl.dsLSP;
            return View(ds);
        }

        public ActionResult HienThiSanPham()
        {
            List<SanPham> ds = csdl.dsSP;
            return View(ds);
        }


        // Trang chính hiển thị loại bên trái, sản phẩm bên phải
        public ActionResult HienThiDSSPtheoLoai(int? maLoai)
        {
            // Lấy danh sách loại sản phẩm
            ViewBag.LoaiSanPham = csdl.dsLSP.ToList();

            // Nếu chưa chọn loại nào thì hiển thị tất cả sản phẩm
            var sanPhams = csdl.dsSP.AsQueryable();
            if (maLoai.HasValue)
            {
                sanPhams = sanPhams.Where(s => s.MaLoai == maLoai);
            }

            return View(sanPhams.ToList());
        }

        public ActionResult TimKiemSanPham(string search)
        {
            var sanPhams = csdl.dsSP.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                sanPhams = sanPhams.Where(s => s.TenSanPham.Contains(search));
            }

            return View(sanPhams.ToList());
        }

        public ActionResult TimKiemTheoLoai(int? maLoai)
        {
            // Lấy danh sách loại sản phẩm để đổ vào dropdown
            ViewBag.LoaiSanPham = new SelectList(csdl.dsLSP.ToList(), "MaLoai", "TenLoai");

            // Nếu chưa chọn loại thì trả về rỗng
            var sanPhams = csdl.dsSP.AsQueryable();
            if (maLoai.HasValue)
            {
                sanPhams = sanPhams.Where(s => s.MaLoai == maLoai);
            }

            return View(sanPhams.ToList());
        }

    }
}