CREATE DATABASE QL_DTDD1
USE QL_DTDD1

CREATE TABLE KHACHHANG
(
	MaKH int PRIMARY KEY,
	HoTen nvarchar(30),
	DienThoai int,
	GioiTinh nvarchar(5),
	SoThich nvarchar(50),
	Email varchar(50),
	MatKhau char(50)
)
CREATE TABLE LOAI
(
	MaLoai int PRIMARY KEY,
	TenLoai nvarchar(30)
)
CREATE TABLE SANPHAM
(
	MaSP int PRIMARY KEY,
	TenSP nvarchar(30),
	DuongDan char(30),
	Gia float,
	MoTa nvarchar(50),
	MaLoai int FOREIGN KEY(MaLoai) REFERENCES LOAI(MaLoai)
)
CREATE TABLE GIOHANG
(
	MaGH int PRIMARY KEY,
	SoLuong float,
	Ngay varchar(50),
	MaKH int FOREIGN KEY(MaKH) REFERENCES KHACHHANG(MaKH),
	MaSP int FOREIGN KEY(MaSP) REFERENCES SANPHAM(MaSP)
)

-- Thêm dữ liệu vào bảng KHACHHANG
INSERT INTO KHACHHANG (MaKH, HoTen, DienThoai, GioiTinh, SoThich, Email, MatKhau)
VALUES 
('1', N'Nguyễn Văn A', 912345678, N'Nam', N'Xem phim', 'vana@gmail.com', '123456'),
('2', N'Trần Thị B', 934567890, N'Nữ', N'Mua sắm', 'thib@gmail.com', 'abcdef'),
('3', N'Lê Văn C', 976543210, N'Nam', N'Chơi game', 'vanc@gmail.com', 'qwerty');

-- Thêm dữ liệu vào bảng LOAI
INSERT INTO LOAI (MaLoai, TenLoai)
VALUES
('1', N'Nokia'),
('2', N'SamSung'),
('3', N'Motorola'),
('4', N'LG'),
('5', N'Oppo'),
('6', N'Iphone'),
('7', N'Bphone');

-- Thêm dữ liệu vào bảng SANPHAM
INSERT INTO SANPHAM (MaSP, TenSP, DuongDan, Gia, MoTa, MaLoai)
VALUES
-- Iphone
(1, N'iPhone 15 Pro Max', 'iphone15.jpg', 25000000, N'Bản Pro Max 256GB', 6),
(2, N'iPhone 14', 'iphone14.jpg', 18000000, N'Bản 128GB', 6),
(3, N'iPhone SE 2022', 'iphonese.jpg', 12000000, N'Bản 64GB', 6),

-- Samsung
(4, N'Samsung Galaxy S24 Ultra', 'samsungS24.jpg', 22000000, N'Bản 256GB', 2),
(5, N'Samsung Galaxy Z Fold5', 'zfold5.jpg', 35000000, N'Màn hình gập', 2),
(6, N'Samsung Galaxy A54', 'galaxya54.jpg', 9500000, N'Mẫu tầm trung', 2),

-- Nokia
(7, N'Nokia G22', 'nokiag22.jpg', 4500000, N'Pin 3 ngày', 1),
(8, N'Nokia C32', 'nokiac32.jpg', 3500000, N'Camera 50MP', 1),
(9, N'Nokia XR21', 'nokiaxr21.jpg', 12000000, N'Bền, chống nước', 1),

-- Motorola
(10, N'Motorola Edge 40', 'motoedge40.jpg', 15000000, N'Màn hình OLED', 3),
(11, N'Motorola Razr 40', 'motorazr40.jpg', 20000000, N'Điện thoại gập', 3),
(12, N'Motorola G73', 'motog73.jpg', 7000000, N'Chip Dimensity 930', 3),

-- LG
(13, N'LG Velvet', 'lgvelvet.jpg', 12000000, N'Thiết kế mỏng nhẹ', 4),
(14, N'LG Wing', 'lgwing.jpg', 18000000, N'Màn hình xoay độc đáo', 4),
(15, N'LG G8 ThinQ', 'lgg8.jpg', 10000000, N'Cử chỉ điều khiển không chạm', 4),

-- Oppo
(16, N'Oppo Find X6 Pro', 'findx6.jpg', 23000000, N'Camera 1 inch', 5),
(17, N'Oppo Reno10 Pro+', 'reno10pro.jpg', 16000000, N'Sạc nhanh 100W', 5),
(18, N'Oppo A78', 'oppoa78.jpg', 7000000, N'Mẫu phổ thông', 5),

-- Bphone
(19, N'Bphone B86', 'bphoneb86.jpg', 8000000, N'Thiết kế không phím bấm', 7),
(20, N'Bphone A40', 'bphonea40.jpg', 6000000, N'Máy tầm trung', 7),
(21, N'Bphone B40', 'bphoneb40.jpg', 5000000, N'Máy giá rẻ', 7);


-- Thêm dữ liệu vào bảng GIOHANG
INSERT INTO GIOHANG (MaGH, SoLuong, Ngay, MaKH, MaSP)
VALUES
(1, 1, '2025-09-01', 1, 1),   -- KH01 mua iPhone 15 Pro Max
(2, 2, '2025-09-02', 2, 4),   -- KH02 mua Samsung Galaxy S24 Ultra
(3, 1, '2025-09-03', 1, 13),  -- KH01 mua LG Velvet
(4, 1, '2025-09-04',3, 7);   -- KH03 mua Nokia G22

delete from KHACHHANG
delete from SANPHAM
delete from LOAI
delete from GIOHANG
drop table KHACHHANG
drop table SANPHAM
drop table LOAI
drop table GIOHANG