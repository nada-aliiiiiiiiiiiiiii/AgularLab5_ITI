import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { StudentServices } from '../../../Services/student-services';
import { DepartmentServices } from '../../../Services/department-services';

@Component({
  selector: 'app-add',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './add.html',
  styleUrls: ['./add.css']
})
export class Add implements OnInit {

  form!: FormGroup;
  departments: any[] = [];

  constructor(
    private fb: FormBuilder,
    private studentService: StudentServices,
    private departmentService: DepartmentServices,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.form = this.fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      gpa: ['', Validators.required],
      grade: ['', Validators.required],
      department_ID: ['', Validators.required],
      subjects_IDs: ['', Validators.required] // user enters comma-separated IDs
    });

    this.loadDepartments();
  }

  loadDepartments() {
    this.departmentService.getAll(1).subscribe({
      next: (res: any) => this.departments = res.departments || [],
      error: (err) => console.error(err)
    });
  }

  submit() {
    if (this.form.invalid) {
      alert('Please fill all required fields and enter subjects IDs.');
      return;
    }


    const subjectsString: string = this.form.value.subjects_IDs;
    const subjectsArray = subjectsString.split(',').map(id => +id.trim());

    const studentData = { ...this.form.value, subjects_IDs: subjectsArray };

    this.studentService.create(studentData).subscribe({
      next: () => {
        alert('Student Created Successfully');
        this.router.navigate(['/students']);
      },
      error: (err) => {
        console.error(err);
        alert('Error creating student. Make sure subjects IDs are valid.');
      }
    });
  }
}
