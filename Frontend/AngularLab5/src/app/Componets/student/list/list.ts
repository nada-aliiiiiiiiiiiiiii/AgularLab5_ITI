import { Component, OnInit } from '@angular/core';
import { StudentServices } from '../../../Services/student-services';
import { Student } from '../../../_models/student';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-list',
  imports: [FormsModule,CommonModule, RouterModule],
  templateUrl: './list.html',
  styleUrl: './list.css',
})
export class List implements OnInit {

  students: any[] = [];
  pageNumber: number = 1;
  totalPages: number = 1;

  searchFirstName: string = '';
  searchLastName: string = '';
  searchDepartmentId?: number;

  loading = false;

  constructor(private studentService: StudentServices) {}

  ngOnInit(): void {
    this.loadStudents();
  }

  loadStudents() {
    this.loading = true;

    this.studentService.getAll(
      this.pageNumber,
      this.searchFirstName,
      this.searchLastName,
      undefined,
      undefined,
      this.searchDepartmentId
    )
    .subscribe({
      next: (res: any) => {
        this.students = res.students || [];
        this.totalPages = res.paginationInfo?.totalPages || 1;
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  search() {
    this.pageNumber = 1;
    this.loadStudents();
  }

  nextPage() {
    if (this.pageNumber < this.totalPages) {
      this.pageNumber++;
      this.loadStudents();
    }
  }

  prevPage() {
    if (this.pageNumber > 1) {
      this.pageNumber--;
      this.loadStudents();
    }
  }

  deleteStudent(id: number) {
    if (!confirm("Are you sure you want to delete this student?")) return;

    this.studentService.delete(id).subscribe(() => {
      this.loadStudents();
    });
  }
}