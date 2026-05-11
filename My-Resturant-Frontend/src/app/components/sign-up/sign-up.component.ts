import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgIf, CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { editUser, signUpUser } from '../../interFaces/User';
import { userServices } from '../../services/user.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-sign-up',
  standalone: true,
  imports: [FormsModule, NgIf, CommonModule, RouterModule],
  templateUrl: './sign-up.component.html',
  styleUrls: ['./sign-up.component.css']
})
export class SignUpComponent {
  user: signUpUser = {
    firstName: '',
    lastName: '',
    email: '',
    password: '',
    phone: ''
  };

  repeatedPassword: string = '';
  isLoading: boolean = false;
  errorMessage: string = '';
  successMessage: string = '';
  showPassword: boolean = false;
  showConfirmPassword: boolean = false;

  constructor(
    private userServices: userServices,
    private authServices: AuthService,
    private router: Router
  ) {}

  validateForm(): boolean {
    this.errorMessage = '';

    if (!this.user.firstName || !this.user.lastName || !this.user.email ||
        !this.user.password || !this.user.phone) {
      this.errorMessage = 'All fields are required';
      return false;
    }

    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailPattern.test(this.user.email)) {
      this.errorMessage = 'Please enter a valid email address';
      return false;
    }

    if (this.user.password.length < 6) {
      this.errorMessage = 'Password must be at least 6 characters long';
      return false;
    }

    if (this.user.password !== this.repeatedPassword) {
      this.errorMessage = 'Passwords do not match';
      return false;
    }

    return true;
  }

  onSubmit() {
    if (!this.validateForm()) return;

    this.isLoading = true;
    this.errorMessage = '';

    this.userServices.AddCustomer(this.user).subscribe({
      next: () => {
        this.successMessage = 'Account created successfully! Logging you in...';
        this.authServices.LogIn(this.user.email, this.user.password).subscribe({
          next: (token) => {
            localStorage.setItem('token', token);
            setTimeout(() => {
              this.router.navigate(['/CustomerNavigation']);
            }, 1500);
          },
          error: (error) => {
            this.isLoading = false;
            this.errorMessage = 'Login failed. Please try logging in manually.';
            console.error(error);
          }
        });
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = error.error?.message || 'Registration failed. Please try again.';
        console.error(error);
      }
    });
  }

  togglePassword() {
    this.showPassword = !this.showPassword;
  }

  toggleConfirmPassword() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }
  // Add these methods to your SignUpComponent class

getPasswordStrength(): string {
  const password = this.user.password;
  if (!password) return '';

  let strength = 0;
  if (password.length >= 6) strength++;
  if (password.match(/[a-z]+/)) strength++;
  if (password.match(/[A-Z]+/)) strength++;
  if (password.match(/[0-9]+/)) strength++;
  if (password.match(/[$@#&!]+/)) strength++;

  if (strength <= 2) return 'weak';
  if (strength <= 4) return 'medium';
  return 'strong';
}

getPasswordStrengthText(): string {
  const strength = this.getPasswordStrength();
  switch(strength) {
    case 'weak': return 'Weak password';
    case 'medium': return 'Medium password';
    case 'strong': return 'Strong password!';
    default: return '';
  }
}

}
