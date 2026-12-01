
export interface User {
  id: number;
  full_Name: string;
  email: string;
  password_Hash?: string; 
  role: 'student' | 'admin';
  createdAt: Date;
}
