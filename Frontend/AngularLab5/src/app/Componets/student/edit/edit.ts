import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { StudentServices } from '../../../Services/student-services';
import { DepartmentServices } from '../../../Services/department-services';

@Component({
  selector: 'app-edit',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './edit.html',
  styleUrls: ['./edit.css']
})
export class Edit implements OnInit {

  form!: FormGroup;
  id!: number;
  departments: any[] = [];
  subjects: any[] = [
    { subjectID: 1, subject_name: 'C#' },
    { subjectID: 2, subject_name: 'OOP' },
    { subjectID: 3, subject_name: 'DB' },
    { subjectID: 4, subject_name: 'Networking' }
  ];

  constructor(
    private route: ActivatedRoute,
    private fb: FormBuilder,
    private studentService: StudentServices,
    private departmentService: DepartmentServices,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.id = Number(this.route.snapshot.paramMap.get('id'));

    this.form = this.fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      gpa: ['', Validators.required],
      grade: ['', Validators.required],
      department_ID: ['', Validators.required],
      subjects_IDs: ['', Validators.required] // user enters comma-separated IDs
    });

    // Load departments first, then student
    this.departmentService.getAll().subscribe({
      next: (res: any) => {
        this.departments = res.departments || res;
        this.loadStudent();
      },
      error: (err) => console.error(err)
    });
  }

  loadStudent() {
    this.studentService.getById(this.id).subscribe({
      next: (s: any) => {
        const names = s.name.split(' ');
        const firstName = names[0] || '';
        const lastName = names.slice(1).join(' ') || '';

        const subjectsIDs = this.subjects
          .filter(sub => s.subjects_Names.includes(sub.subject_name))
          .map(sub => sub.subjectID);

        const department = this.departments.find(d => d.department_name === s.department_Name);

        this.form.patchValue({
          firstName,
          lastName,
          gpa: s.gpa,
          grade: s.grade,
          department_ID: department ? department.departmentID : null,
          subjects_IDs: subjectsIDs.join(',')
        });
      },
      error: (err) => {
        console.error('Error loading student:', err);
        alert('Failed to load student data.');
      }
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

    this.studentService.update(this.id, studentData).subscribe({
      next: () => {
        alert('Student Updated Successfully');
        this.router.navigate(['/students']);
      },
      error: (err) => {
        console.error(err);
        alert('Error updating student. Make sure subjects IDs are valid.');
      }
    });
  }
}
