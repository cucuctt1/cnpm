# StudentAPI - API Documentation

## Base
- Base URL (local default): `http://localhost:5155`
- Base URL (ngrok): `https://<your-be-subdomain>.ngrok-free.app`
- Auth type: Bearer JWT (`Authorization: Bearer <token>`)
- Content type: `application/json`

## Local + Ngrok 2-Tunnel Sync

Use this when frontend and backend are exposed by separate ngrok tunnels.

1. Keep fixed local ports:
- Frontend (Vite): `5173`
- Backend (ASP.NET): `5155`

2. Start backend and frontend locally first.

3. Open two tunnels:
```bash
ngrok http 5155
ngrok http 5173
```

4. Frontend `.env` (Vite):
```env
VITE_API_BASE_URL=/api
VITE_API_PROXY_TARGET=http://127.0.0.1:5155
VITE_FE_NGROK_URL=https://<your-fe-subdomain>.ngrok-free.app
VITE_FE_NGROK_HOST=<your-fe-subdomain>.ngrok-free.app
```

5. Backend `.env` (CORS):
```env
APP_PORT=5155
NGROK_URL=https://<your-fe-subdomain>.ngrok-free.app
CORS_ALLOWED_ORIGINS=http://localhost:5173,http://127.0.0.1:5173,https://<your-fe-subdomain>.ngrok-free.app
CORS_ALLOW_NGROK_WILDCARD=false
```

Notes:
- `NGROK_URL` should be the frontend ngrok URL, not backend ngrok URL.
- If frontend tunnel rotates often, set `CORS_ALLOW_NGROK_WILDCARD=true` for temporary testing.

## Roles
- `ADMIN`
- `LECTURER`
- `STUDENT`

---

## 1) Health

### GET `/api/health/db`
Checks database connectivity.

**Auth:** None

**Success (200)**
```json
{
  "status": "Database connected"
}
```

**Failure (500)**
```json
{
  "status": "Database not reachable"
}
```
or
```json
{
  "status": "Database error"
}
```

---

## Debug Seed Control (Development Only)

### GET `/api/debug/seed/status`
Get current seed status and row counts for each table.

**Auth:** None

**Output (200)**
```json
{
  "environment": "Development",
  "seeded": true,
  "counts": {
    "khoa": 3,
    "hocKy": 2,
    "monHoc": 6,
    "giangVien": 5,
    "sinhVien": 30,
    "lopHocPhan": 12,
    "dangKy": 95,
    "diemMon": 95,
    "users": 26
  }
}
```

### GET `/api/debug/seed/run`
Execute `SeedData.InitializeAsync` manually from a debug link.

**Auth:** None

**Output (200)**
```json
{
  "message": "SeedData executed successfully.",
  "link": "/api/debug/seed/status"
}
```

**Error**
- `403` when environment is not Development

---

## 2) Auth

### POST `/api/auth/login`
Login with username/password.

**Auth:** None

**Input**
```json
{
  "username": "admin",
  "password": "admin@123"
}
```

**Output (200)**
```json
{
  "token": "<jwt>",
  "username": "admin",
  "role": "ADMIN",
  "mustChangePassword": true
}
```

**Error**
- `400` username/password missing
- `401` invalid username or password

### POST `/api/auth/change-password`
Change current user password.

**Auth:** Any authenticated user

**Input**
```json
{
  "currentPassword": "old-pass",
  "newPassword": "new-pass"
}
```

**Output (200)**
```json
{
  "message": "Password changed successfully."
}
```

**Error**
- `400` invalid/missing input or wrong current password
- `401` invalid token subject

---

## 3) Students

### GET `/api/students`
Get all students.

**Auth:** `ADMIN`, `LECTURER`

**Output (200)**
```json
[
  {
    "mssv": "SV001",
    "fullName": "Nguyen Van A",
    "email": "sv001@example.com",
    "dateOfBirth": "2004-01-01T00:00:00",
    "gender": "Male",
    "phone": "0900000001",
    "className": "CTK44",
    "maKhoa": "CNTT"
  }
]
```

### GET `/api/students/{mssv}`
Get student by MSSV.

**Auth:** `ADMIN`, `LECTURER`, `STUDENT`

**Output (200)** same object as above.

**Error:** `404` student not found

### POST `/api/students`
Create student.

**Auth:** `ADMIN`

**Input**
```json
{
  "mssv": "SV002",
  "fullName": "Tran Thi B",
  "email": "sv002@example.com",
  "dateOfBirth": "2004-02-02T00:00:00",
  "gender": "Female",
  "phone": "0900000002",
  "className": "CTK44",
  "maKhoa": "CNTT"
}
```

**Output (201)** student object

**Error**
- `400` MSSV/fullName missing
- `409` student already exists

### PUT `/api/students/{mssv}`
Update student.

**Auth:** `ADMIN`

**Input**
```json
{
  "fullName": "Tran Thi B Updated",
  "email": "sv002.updated@example.com",
  "dateOfBirth": "2004-02-02T00:00:00",
  "gender": "Female",
  "phone": "0900999999",
  "className": "CTK44",
  "maKhoa": "CNTT"
}
```

**Output (200)** updated student object

**Error**
- `400` fullName missing
- `404` student not found

### DELETE `/api/students/{mssv}`
Delete student.

**Auth:** `ADMIN`

**Output:** `204 No Content`

**Error:** `404` student not found

---

## 4) Lecturers

### GET `/api/lecturers`
Get all lecturers.

**Auth:** `ADMIN`

**Output (200)**
```json
[
  {
    "maGiangVien": "GV001",
    "fullName": "Le Van C",
    "email": "gv001@example.com",
    "phone": "0911111111",
    "department": "Computer Science",
    "maKhoa": "CNTT"
  }
]
```

### GET `/api/lecturers/{maGiangVien}`
Get lecturer detail.

**Auth:** `ADMIN`, `LECTURER`

**Output (200)** one lecturer object

**Error:** `404` lecturer not found

---

## 5) Subjects

### GET `/api/subjects`
Get all subjects.

**Auth:** `ADMIN`, `LECTURER`, `STUDENT`

**Output (200)**
```json
[
  {
    "maMonHoc": "MH001",
    "name": "Data Structures",
    "credits": 3,
    "description": "Core course",
    "maKhoa": "CNTT"
  }
]
```

---

## 6) Registrations

### GET `/api/registrations/student/{mssv}`
Get registration list for a student.

**Auth:** `ADMIN`, `LECTURER`, `STUDENT`

**Output (200)**
```json
[
  {
    "mssv": "SV001",
    "mlhp": "LHP001"
  }
]
```

### POST `/api/registrations`
Create registration.

**Auth:** `ADMIN`, `STUDENT`

**Input**
```json
{
  "mssv": "SV001",
  "mlhp": "LHP001"
}
```

**Output (200)**
```json
{
  "message": "Registration created."
}
```

**Error**
- `400` invalid student or class
- `409` already registered

### DELETE `/api/registrations?mssv={mssv}&mlhp={mlhp}`
Delete registration.

**Auth:** `ADMIN`, `STUDENT`

**Output:** `204 No Content`

**Error:** `404` registration not found

---

## 7) Grades

### GET `/api/grades/student/{mssv}`
Get grades by student.

**Auth:** `ADMIN`, `LECTURER`, `STUDENT`

**Output (200)**
```json
[
  {
    "mssv": "SV001",
    "mlhp": "LHP001",
    "diemGK": 7.5,
    "diemQT": 8.0,
    "diemTK": 7.8,
    "ketQua": "PASS"
  }
]
```

### POST `/api/grades`
Create/update grade.

**Auth:** `ADMIN`, `LECTURER`

**Input**
```json
{
  "mssv": "SV001",
  "mlhp": "LHP001",
  "diemGK": 7.5,
  "diemQT": 8.0,
  "diemTK": 7.8
}
```

**Output (200)**
```json
{
  "mssv": "SV001",
  "mlhp": "LHP001",
  "diemGK": 7.5,
  "diemQT": 8.0,
  "diemTK": 7.8,
  "ketQua": "PASS"
}
```

**Error**
- `400` MSSV/MLHP missing
- `400` invalid student or class

---

## 8) Reports

### GET `/api/reports/students/{mssv}/transcript`
Get transcript-style report for student.

**Auth:** `ADMIN`, `LECTURER`, `STUDENT`

**Output (200)**
```json
[
  {
    "mssv": "SV001",
    "mlhp": "LHP001",
    "subjectCode": "MH001",
    "subjectName": "Data Structures",
    "credits": 3,
    "diemGK": 7.5,
    "diemQT": 8.0,
    "diemTK": 7.8,
    "ketQua": "PASS"
  }
]
```

---

## DTO Reference (Input/Output)

### Auth DTOs
- `LoginRequest`: `username`, `password`
- `LoginResponse`: `token`, `username`, `role`, `mustChangePassword`
- `ChangePasswordRequest`: `currentPassword`, `newPassword`

### Student DTOs
- `CreateStudentRequest`: `mssv`, `fullName`, `email?`, `dateOfBirth?`, `gender?`, `phone?`, `className?`, `maKhoa?`
- `UpdateStudentRequest`: `fullName`, `email?`, `dateOfBirth?`, `gender?`, `phone?`, `className?`, `maKhoa?`
- `StudentResponse`: `mssv`, `fullName`, `email?`, `dateOfBirth?`, `gender?`, `phone?`, `className?`, `maKhoa?`

### Lecturer DTOs
- `LecturerResponse`: `maGiangVien`, `fullName`, `email?`, `phone?`, `department?`, `maKhoa?`

### Subject DTOs
- `SubjectResponse`: `maMonHoc`, `name`, `credits`, `description?`, `maKhoa?`

### Grade DTOs
- `UpsertGradeRequest`: `mssv`, `mlhp`, `diemGK?`, `diemQT?`, `diemTK?`
- `GradeResponse`: `mssv`, `mlhp`, `diemGK?`, `diemQT?`, `diemTK?`, `ketQua?`
