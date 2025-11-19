import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Student } from '../_models/student';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class StudentServices {
  private baseUrl = 'https://localhost:7116/api/Student';

  constructor(private http: HttpClient) {}

  // GET ALL + SEARCH + PAGINATION
  getAll(
    pageNumber: number = 1,
    firstName?: string,
    lastName?: string,
    gpa?: number,
    grade?: number,
    departmentId?: number
  ): Observable<any> {
    let params = new HttpParams().set('PageNumber', pageNumber);
    if (firstName) params = params.set('FirstName', firstName);
    if (lastName) params = params.set('LastName', lastName);
    if (gpa) params = params.set('GPA', gpa);
    if (grade) params = params.set('Grade', grade);
    if (departmentId) params = params.set('Department_ID', departmentId);
    return this.http.get(`${this.baseUrl}/A_GetAllStudent`, { params });
  }

  // GET BY ID (id as query param)
  getById(id: number): Observable<any> {
    const params = new HttpParams().set('id', id);
    return this.http.get(`${this.baseUrl}/GetStudentByID`, { params });
  }

  // CREATE
  create(student: Student): Observable<any> {
    return this.http.post(`${this.baseUrl}/create Student`, student);
  }

  // UPDATE
  update(id: number, student: Student): Observable<any> {
    const params = new HttpParams().set('id', id);
    return this.http.put(`${this.baseUrl}/Updata Student By ID`, student, { params });
  }

  // DELETE
  delete(id: number): Observable<any> {
    const params = new HttpParams().set('id', id);
    return this.http.delete(`${this.baseUrl}/A_Delete Student`, { params });
  }
}
