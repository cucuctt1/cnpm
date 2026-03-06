export interface Grade {
  mssv: string;
  mlhp: string;
  diemGK?: number;
  diemQT?: number;
  diemTK?: number;
  ketQua?: string;
}

export interface UpsertGradeRequest {
  mssv: string;
  mlhp: string;
  diemGK?: number;
  diemQT?: number;
  diemTK?: number;
}
