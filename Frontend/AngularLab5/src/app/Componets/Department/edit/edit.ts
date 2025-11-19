import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { DepartmentServices } from '../../../Services/department-services';

interface DepartmentUpdate {
  department_name: string;
  subjects_IDs: number[];
}

@Component({
  selector: 'app-department-edit',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './edit.html',
  styleUrls: ['./edit.css']
})
export class Edit implements OnInit {

  departmentID!: number;
  department_name: string = '';
  subjectsInput: string = ''; // comma-separated string of IDs

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private deptService: DepartmentServices
  ) {}

  ngOnInit(): void {
    this.departmentID = Number(this.route.snapshot.paramMap.get('id'));
    this.loadDepartment();
  }

  loadDepartment() {
    this.deptService.getById(this.departmentID).subscribe({
      next: (res: any) => {
        const dep = res.departments?.[0] || res[0]; // depends on API
        if (dep) {
          this.department_name = dep.department_name;
          this.subjectsInput = dep.subjects?.map((s: any) => s.subjectID).join(',') || '';
        }
      },
      error: (err) => console.error('Error loading department:', err)
    });
  }

  onSubmit() {
    const subjects_IDs = this.subjectsInput
      .split(',')
      .map(id => +id.trim())
      .filter(id => !isNaN(id));

    const payload: DepartmentUpdate = {
      department_name: this.department_name,
      subjects_IDs
    };

    this.deptService.update(this.departmentID, payload).subscribe({
      next: () => {
        alert('Department updated successfully!');
        this.router.navigate(['/departments']);
      },
      error: (err) => {
        console.error('Error updating department:', err);
        alert('Failed to update department');
      }
    });
  }
}
