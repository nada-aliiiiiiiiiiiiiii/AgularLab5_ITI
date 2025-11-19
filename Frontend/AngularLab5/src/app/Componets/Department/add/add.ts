import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { DepartmentServices } from '../../../Services/department-services';

@Component({
  selector: 'app-department-add',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './add.html',
  styleUrls: ['./add.css']
})
export class Add implements OnInit {

  form!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private service: DepartmentServices,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      department_name: ['', Validators.required] ,
      subjects_IDs:[[]]
      
    });
  }

  submit() {
    if (this.form.invalid) return;

    this.service.create(this.form.value).subscribe({
      next: () => {
        alert("Department Created");
        this.router.navigate(['/departments']);
      },
      error: (err) => {
        console.error('Error creating department:', err);
        alert('Failed to create department');
      }
    });
  }

}
