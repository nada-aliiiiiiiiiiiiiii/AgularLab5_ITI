import { Component } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthServices } from '../../../Services/auth-services';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {

  loginForm: any;

  constructor(
    private fb: FormBuilder,
    private auth: AuthServices,
    private router: Router
  ) {}

  ngOnInit() {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });
  }

  onSubmit() {

  if (this.loginForm.invalid) {
    alert("Please fill all fields");
    return;
  }

  this.auth.login(this.loginForm.value).subscribe({
    next: (res: any) => {
      console.log("Login Success:", res);

      // Save token
      localStorage.setItem("token", res.token);

      // Redirect to Dashboard
      this.router.navigate(['/dashboard']);
    },
    error: (err) => {
      console.error("Login Error:", err);
      alert("Invalid Email or Password");
    }
  });
}

}
