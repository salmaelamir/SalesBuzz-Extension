import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-login', standalone: true, imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.component.html'
})
export class LoginComponent {
  userName = '';
  password = '';
  error = '';
  busy = false;

  constructor(private auth: AuthService, private router: Router) {}

  submit(): void {
    this.error = ''; this.busy = true;
    this.auth.login({ userName: this.userName, password: this.password }).subscribe({
      next: () => { this.busy = false; this.router.navigateByUrl('/products'); },
      error: (e: any) => { this.busy = false; this.error = e?.error?.message ?? 'Login failed.'; }
    });
  }
}
