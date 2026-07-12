import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

import { AuthService } from '../../core/services/auth.service';
import { AlertService } from '../../core/services/alert.service';

@Component({
  selector: 'app-login',

  standalone: true,

  imports: [CommonModule, ReactiveFormsModule],

  templateUrl: './login.html',

  styleUrls: ['./login.css'],
})
export class LoginComponent {
  loginForm!: FormGroup;

  loading = false;

  constructor(
    private fb: FormBuilder,

    private authService: AuthService,

    private alert: AlertService,

    private router: Router,
  ) {
    this.createForm();
  }

  createForm() {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],

      password: ['', [Validators.required, Validators.minLength(4)]],
    });
  }

  login() {
    if (this.loginForm.invalid) {
      this.alert.warning('Please enter valid login details');

      return;
    }

    this.loading = true;

    const data= {
      "Api_Action":"GetLoginData",
      "Device_Id":"D001",
      "Sync_Time":"",
      "Company_Code":this.loginForm?.get("email")?.value,
      "Api_Body":{
        "Username":this.loginForm?.get("email")?.value,
        "Pw":this.loginForm?.get("password")?.value,
      }
    }

    this.authService.login(data).subscribe({
      next: (response: any) => {
        this.loading = false;

        if (response.success) {
          this.authService.saveToken(response.token);

          localStorage.setItem(
            'locations',

            JSON.stringify(response.locations),
          );

          this.alert.success('Login successful');

          this.router.navigate(['/purchase']);
        } else {
          this.alert.error(response.message);
        }
      },

      error: () => {
        this.loading = false;

        this.alert.error('Invalid username or password');
      },
    });
  }

}
