import { Component, signal } from '@angular/core';
import { Router, RouterModule, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet,RouterModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('college-system');

  constructor(private router: Router) {}
  
  logout() {
    localStorage.removeItem('token');
    this.router.navigate(['/auth/login']);
  }
}
