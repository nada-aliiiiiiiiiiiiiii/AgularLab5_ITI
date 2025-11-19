import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';
import { Department } from '../_models/department';

@Injectable({
  providedIn: 'root',
})
export class DepartmentServices
{
   private baseUrl = 'https://localhost:7116/api/Department';

  constructor(private http: HttpClient) {}

  // GET ALL + SEARCH + PAGINATION
  getAll(
    pageNumber: number = 1,
    deptId?: number,
    deptName?: string,
  ): Observable<any> {

    let params = new HttpParams().set('PageNumber', pageNumber);

    if (deptId) params = params.set('DepartmentID', deptId);
    if (deptName) params = params.set('Department_name', deptName);
   
    return this.http.get(`${this.baseUrl}/Get All Departments`, { params });
  }

  

  // CREATE
  create(dep: Department): Observable<any> {
    return this.http.post(`${this.baseUrl}/A_Create New  Department`, dep);
  }

  // UPDATE
  update(id: number, dep: Department): Observable<any> {
    return this.http.put(`${this.baseUrl}/A_Update Department`, dep, {
      params: { id }
    });
  }

  // DELETE
  delete(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/A_Remove Department`, {
      params: { id }
    });
  }

  // GET BY ID
getById(id: number): Observable<any> {
  const params = new HttpParams().set('DepartmentID', id);
  return this.http.get(`${this.baseUrl}/Get All Departments`, { params });
}

  
}
