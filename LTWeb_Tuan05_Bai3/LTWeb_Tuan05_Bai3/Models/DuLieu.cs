using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;

namespace LTWeb_Tuan05_Bai3.Models
{
    public class DuLieu
    {
        static string strcon = "Data Source = LAPTOP-CV633IP1; database = QL_DTDD1;User ID = sa; Password = teduypham@264; TrustServerCertificate=true";
        SqlConnection con = new SqlConnection(strcon);
        public List<LoaiSanPham> dsLSP = new List<LoaiSanPham>();
        public List<SanPham> dsSP = new List<SanPham>();
        public DuLieu() 
        {
            ThietLap_DSLSP();
            ThietLap_DSSP();
        }

        public void ThietLap_DSLSP()
        {
            // truy van ban Loai san pham 
            // // tao du lieu cho dnah sach Loai san pham  
            SqlDataAdapter da = new SqlDataAdapter("select * from LOAI", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            // ket qua thuc hien
            foreach (DataRow dr in dt.Rows)
            {
                var lsp = new LoaiSanPham();
                lsp.MaLoai = int.Parse(dr["MaLoai"].ToString());
                lsp.TenLoai = dr["TenLoai"].ToString();

                dsLSP.Add(lsp);
            }
        }

        public void ThietLap_DSSP()
        {
            // truy van ban san pham 
            // // tao du lieu cho dnah sach san pham  
            SqlDataAdapter da = new SqlDataAdapter("select * from SANPHAM", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            // ket qua thuc hien
            foreach (DataRow dr in dt.Rows)
            {
                var sp = new SanPham();
                sp.MaSanPham = int.Parse(dr["MaSP"].ToString());
                sp.TenSanPham = dr["TenSP"].ToString();
                sp.DuongDan = dr["DuongDan"].ToString();
                sp.Gia = float.Parse(dr["Gia"].ToString());
                sp.MoTa = dr["MoTa"].ToString();
                sp.MaLoai = int.Parse(dr["MaLoai"].ToString());
                dsSP.Add(sp);
            }
        }

        public LoaiSanPham ChiTietLoaiSanPham(int maLoai)
        {
            LoaiSanPham LoaiCL = new LoaiSanPham();
            string loivao = String.Format("Select * from LOAISANPHAM where MaLoai = {0}", maLoai);
            SqlDataAdapter da = new SqlDataAdapter(loivao, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            LoaiCL.MaLoai = int.Parse(dt.Rows[0]["MaLoai"].ToString());
            LoaiCL.TenLoai = dt.Rows[0]["TenLoai"].ToString();


            return LoaiCL;
        }

    }
}