-- =============================================
-- STUDENT PORTAL DATABASE SETUP
-- =============================================

DROP DATABASE IF EXISTS student_portal;
CREATE DATABASE student_portal CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE student_portal;

-- =============================================
-- 1️⃣ KHOA
-- =============================================
CREATE TABLE KHOA (
    MA_KHOA VARCHAR(10) PRIMARY KEY,
    MA_GIANG_VIEN VARCHAR(10), -- Truong khoa (optional)
    TEN_KHOA VARCHAR(100) NOT NULL,
    MO_TA TEXT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
-- 2️⃣ GIANG_VIEN
-- =============================================
CREATE TABLE GIANG_VIEN (
    MA_GIANG_VIEN VARCHAR(10) PRIMARY KEY,
    EMAIL VARCHAR(100) UNIQUE,
    BO_MON VARCHAR(100),
    HO_VA_TEN VARCHAR(100) NOT NULL,
    SDT VARCHAR(15),
    MA_KHOA VARCHAR(10),
    CONSTRAINT FK_GV_KHOA
        FOREIGN KEY (MA_KHOA)
        REFERENCES KHOA(MA_KHOA)
        ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
-- 3️⃣ SINH_VIEN
-- =============================================
CREATE TABLE SINH_VIEN (
    MSSV VARCHAR(10) PRIMARY KEY,
    LOP VARCHAR(50),
    EMAIL VARCHAR(100) UNIQUE,
    HO_VA_TEN VARCHAR(100) NOT NULL,
    NGAY_SINH DATE,
    GIOI_TINH VARCHAR(10),
    SDT VARCHAR(15),
    MA_KHOA VARCHAR(10),
    CONSTRAINT FK_SV_KHOA
        FOREIGN KEY (MA_KHOA)
        REFERENCES KHOA(MA_KHOA)
        ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
-- 4️⃣ HOC_KY
-- =============================================
CREATE TABLE HOC_KY (
    MA_HK VARCHAR(10) PRIMARY KEY,
    NAM_HOC VARCHAR(20),
    NGAY_BD DATE,
    NGAY_KT DATE,
    TEN_HK VARCHAR(50)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
-- 5️⃣ MON_HOC
-- =============================================
CREATE TABLE MON_HOC (
    MA_MON_HOC VARCHAR(10) PRIMARY KEY,
    SO_TIN_CHI INT NOT NULL,
    TEN_MON_HOC VARCHAR(100) NOT NULL,
    MO_TA TEXT,
    MA_KHOA VARCHAR(10),
    CONSTRAINT FK_MON_KHOA
        FOREIGN KEY (MA_KHOA)
        REFERENCES KHOA(MA_KHOA)
        ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
-- 6️⃣ LOP_HOC_PHAN
-- =============================================
CREATE TABLE LOP_HOC_PHAN (
    MLHP VARCHAR(10) PRIMARY KEY,
    MA_GIANG_VIEN VARCHAR(10),
    MA_HK VARCHAR(10),
    MA_MON_HOC VARCHAR(10),
    TEN_LOP VARCHAR(100),
    SO_TIET INT,
    NGAY_BD DATE,
    PHONG_HOC VARCHAR(50),
    CONSTRAINT FK_LHP_GV
        FOREIGN KEY (MA_GIANG_VIEN)
        REFERENCES GIANG_VIEN(MA_GIANG_VIEN)
        ON DELETE SET NULL,
    CONSTRAINT FK_LHP_HK
        FOREIGN KEY (MA_HK)
        REFERENCES HOC_KY(MA_HK)
        ON DELETE CASCADE,
    CONSTRAINT FK_LHP_MON
        FOREIGN KEY (MA_MON_HOC)
        REFERENCES MON_HOC(MA_MON_HOC)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
-- 7️⃣ DANG_KY
-- =============================================
CREATE TABLE DANG_KY (
    MSSV VARCHAR(10),
    MLHP VARCHAR(10),
    PRIMARY KEY (MSSV, MLHP),
    CONSTRAINT FK_DK_SV
        FOREIGN KEY (MSSV)
        REFERENCES SINH_VIEN(MSSV)
        ON DELETE CASCADE,
    CONSTRAINT FK_DK_LHP
        FOREIGN KEY (MLHP)
        REFERENCES LOP_HOC_PHAN(MLHP)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
-- 8️⃣ DIEM_MON
-- =============================================
CREATE TABLE DIEM_MON (
    MSSV VARCHAR(10),
    MLHP VARCHAR(10),
    DIEM_GK DECIMAL(4,2),
    DIEM_QT DECIMAL(4,2),
    DIEM_TK DECIMAL(4,2),
    KET_QUA VARCHAR(20),
    PRIMARY KEY (MSSV, MLHP),
    CONSTRAINT FK_DIEM_SV
        FOREIGN KEY (MSSV)
        REFERENCES SINH_VIEN(MSSV)
        ON DELETE CASCADE,
    CONSTRAINT FK_DIEM_LHP
        FOREIGN KEY (MLHP)
        REFERENCES LOP_HOC_PHAN(MLHP)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
-- 🔐 9️⃣ USERS (Login System)
-- =============================================
CREATE TABLE USERS (
    USER_ID INT AUTO_INCREMENT PRIMARY KEY,
    USERNAME VARCHAR(50) UNIQUE NOT NULL,
    PASSWORD_HASH VARCHAR(255) NOT NULL,
    ROLE ENUM('ADMIN','LECTURER','STUDENT') NOT NULL,
    MUST_CHANGE_PASSWORD BOOLEAN DEFAULT TRUE,
    MSSV VARCHAR(10),
    MA_GIANG_VIEN VARCHAR(10),
    CONSTRAINT FK_USER_SV
        FOREIGN KEY (MSSV)
        REFERENCES SINH_VIEN(MSSV)
        ON DELETE CASCADE,
    CONSTRAINT FK_USER_GV
        FOREIGN KEY (MA_GIANG_VIEN)
        REFERENCES GIANG_VIEN(MA_GIANG_VIEN)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
-- DONE
-- =============================================