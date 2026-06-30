import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from 'src/app/core/services/auth.service';
import { TokenService } from 'src/app/core/services/token.service';
import { NotificationService } from 'src/app/shared/services/notification.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
 isSubmitting = false;

  constructor(private fb: FormBuilder,private authService: AuthService,private notification: NotificationService,
    private tokenService: TokenService,private router: Router) {}

  loginForm = this.fb.group({
    email: [
      '',
      [
        Validators.required,
        Validators.email
      ]
    ],

    password: [
      '',
      [
        Validators.required,
        Validators.minLength(8)
      ]
    ]
  });

   onSubmit(): void {

    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    console.log(this.loginForm.value);

this.isSubmitting = true;

this.authService
  .login(this.loginForm.value as any)
  .subscribe({

    next: response => {

      this.tokenService.setTokens(
        response.accessToken,
        response.refreshToken
      );
       this.tokenService.setUser(response.user);
      this.router.navigate([
        '/dashboard'
      ]);
    },

    error: error => {

this.notification.error('Failed to login.');
      this.isSubmitting = false;

  this.notification.error(
    error.error?.message ?? 'An error occurred during login.'
  );
    }
  });
  }
  
}
