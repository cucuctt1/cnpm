export interface Student {
  mssv: string;
  fullName: string;
  email: string;
  dateOfBirth: string;
  gender: string;
  phone: string;
  className: string;
  maKhoa: string;
}

export interface CreateStudentRequest {
  mssv: string;
  fullName: string;
  email?: string;
  dateOfBirth?: string;
  gender?: string;
  phone?: string;
  className?: string;
  maKhoa?: string;
}

export interface UpdateStudentRequest {
  fullName: string;
  email?: string;
  dateOfBirth?: string;
  gender?: string;
  phone?: string;
  className?: string;
  maKhoa?: string;
}
