import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DepartmentServices } from '../../../Services/department-services';

@Component({
  selector: 'app-department-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './list.html',
  styleUrls: ['./list.css']
})
export class List implements OnInit {

  departments: any[] = [];
  pageNumber = 1;
  totalPages = 1;

  searchId: number | null = null;

  constructor(private departmentService: DepartmentServices) {}

  ngOnInit(): void {
    this.load();
  }

  load() {
    if (this.searchId) {
      this.departmentService.getById(this.searchId).subscribe({
        next: (res: any) => {
          this.departments = res.departments || [];
          this.totalPages = 1;
          this.pageNumber = 1;
        },
        error: (err) => {
          console.error('Error loading department by ID:', err);
          this.departments = [];
        }
      });
    } else {
      this.departmentService.getAll(this.pageNumber).subscribe({
        next: (res: any) => {
          this.departments = res.departments || [];
          this.totalPages = res.paginationInfo?.totalPages || 1;
          this.pageNumber = res.paginationInfo?.currentPage || 1;
        },
        error: (err) => {
          console.error('Error loading departments:', err);
        }
      });
    }
  }

  onSearchIdChange(value: number) {
    this.searchId = value;
    this.pageNumber = 1;
    this.load();
  }

  nextPage() {
    if (this.pageNumber < this.totalPages) {
      this.pageNumber++;
      this.load();
    }
  }

  prevPage() {
    if (this.pageNumber > 1) {
      this.pageNumber--;
      this.load();
    }
  }

  deleteDepartment(id: number) {
    if (!confirm("Are you sure you want to delete this department?")) return;

    this.departmentService.delete(id).subscribe(() => {
      this.load();
    }, err => {
      console.error('Error deleting department:', err);
    });
  }

}
