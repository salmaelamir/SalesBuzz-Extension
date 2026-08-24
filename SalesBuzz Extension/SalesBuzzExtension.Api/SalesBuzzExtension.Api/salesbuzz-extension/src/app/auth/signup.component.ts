import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-signup', standalone: true, imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './signup.component.html'
})
export class SignupComponent {
  form = { userName: '', password: '', roleID: 'user', fullName: '', email: '', buid: 'C100' };
  error = ''; success = '';
  constructor(private auth: AuthService, private router: Router) {}

  submit(): void {
    this.error = ''; this.success = '';
    this.auth.signup(this.form).subscribe({
      next: () => { this.success = 'Account created. You can now log in.'; setTimeout(() => this.router.navigateByUrl('/login'), 500); },
      error: (e: any) => this.error = e?.error?.message ?? 'Signup failed.'
    });
  }
}
