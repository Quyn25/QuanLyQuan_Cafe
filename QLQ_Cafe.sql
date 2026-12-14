-- Tạo Cơ sở dữ liệu
CREATE DATABASE QL_QuanCafe;
GO

USE QL_QuanCafe;
GO

-- =============================================
-- 1. NHÓM KHU VỰC & BÀN (Lầu trên, Lầu dưới...)
-- =============================================
CREATE TABLE KhuVuc (
    MaKhuVuc INT IDENTITY(1,1) PRIMARY KEY,
    TenKhuVuc NVARCHAR(50) NOT NULL -- 'Lầu dưới (Tầng trệt)', 'Lầu trên (Tầng 1)', 'Sân vườn'
);

CREATE TABLE Ban (
    MaBan INT IDENTITY(1,1) PRIMARY KEY,
    TenBan NVARCHAR(50) NOT NULL,
    MaKhuVuc INT FOREIGN KEY REFERENCES KhuVuc(MaKhuVuc) ON DELETE SET NULL,
    TrangThai NVARCHAR(20) DEFAULT N'Trống' -- 'Trống', 'Có khách', 'Đã đặt'
);

-- =============================================
-- 2. NHÓM DANH MỤC, MENU & SỐ LƯỢNG TỒN KHO
-- =============================================
CREATE TABLE LoaiMon (
    MaLoai INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai NVARCHAR(50) NOT NULL -- 'Cà phê', 'Trà & Trà sữa', 'Nước ép & Sinh tố', 'Đồ ăn vặt'
);

CREATE TABLE Mon (
    MaMon INT IDENTITY(1,1) PRIMARY KEY, --nhạp nhưu v thì set mã chỉ đọc 

    TenMon NVARCHAR(100) NOT NULL,
    MaLoai INT FOREIGN KEY REFERENCES LoaiMon(MaLoai) ON DELETE CASCADE,
    GiaBan DECIMAL(18,0) NOT NULL,     -- Giá bán cho khách
    GiaNhap DECIMAL(18,0) DEFAULT 0,   -- Giá vốn (dùng để tính Lãi = Giá bán - Giá nhập)
    DVT NVARCHAR(20) DEFAULT N'Ly',    -- Đơn vị tính: Ly, Tách, Chai
    SoLuongTon INT DEFAULT 0,          -- Số lượng tồn kho cụ thể của đồ uống/sản phẩm
    TrangThai BIT DEFAULT 1            -- 1: Đang bán, 0: Ngưng bán
);

-- =============================================
-- 3. NHÓM NHÂN VIÊN & TÀI KHOẢN
-- =============================================
CREATE TABLE NhanVien (
    MaNV VARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15),
    ChucVu NVARCHAR(50) NOT NULL,      -- 'Quản lý', 'Thu ngân', 'Phục vụ', 'Pha chế'
    NgayVaoLam DATE DEFAULT GETDATE()
);

CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50) PRIMARY KEY,
    MatKhau VARCHAR(255) NOT NULL,
    MaNV VARCHAR(10) UNIQUE FOREIGN KEY REFERENCES NhanVien(MaNV) ON DELETE CASCADE,
    QuyenHan NVARCHAR(20) DEFAULT N'Staff' -- 'Admin', 'Staff'
);

-- =============================================
-- 4. NHÓM HÓA ĐƠN & CHI TIẾT BILL
-- =============================================
CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    MaBan INT FOREIGN KEY REFERENCES Ban(MaBan),
    MaNV VARCHAR(10) FOREIGN KEY REFERENCES NhanVien(MaNV), -- Nhân viên lập bill
    NgayLap DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,0) DEFAULT 0,
    GiamGia DECIMAL(18,0) DEFAULT 0,
    ThanhTien DECIMAL(18,0) DEFAULT 0,
    TrangThai BIT DEFAULT 0 -- 0: Chưa thanh toán (Khách đang ngồi), 1: Đã thanh toán
);

CREATE TABLE ChiTietHoaDon (
    MaHD INT FOREIGN KEY REFERENCES HoaDon(MaHD) ON DELETE CASCADE,
    MaMon INT FOREIGN KEY REFERENCES Mon(MaMon),
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,0) NOT NULL,   -- Giá bán tại thời điểm lập hóa đơn
    GiaNhap DECIMAL(18,0) NOT NULL,  -- Giá vốn tại thời điểm lập (để chốt lãi chính xác)
    ThanhTien AS (SoLuong * DonGia),
    PRIMARY KEY (MaHD, MaMon)
);
DROP TABLE IF EXISTS TaiKhoan;

select * from Mon
UPDATE Mon
SET DVT = N'Đĩa'
WHERE TenMon LIKE N'Bánh%';
GO