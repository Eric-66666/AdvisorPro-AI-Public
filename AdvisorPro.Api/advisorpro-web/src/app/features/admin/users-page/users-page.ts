import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormGroupDirective, ReactiveFormsModule, Validators } from '@angular/forms';

import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { CreateUserRequest, UserListItem } from '../../../core/models/user.model';
import { UsersService } from '../../../core/services/users.service';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIconModule } from '@angular/material/icon';
import { Router } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';

@Component({
  selector: 'app-users-page',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatTableModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatIconModule,
    MatToolbarModule
  ],
  templateUrl: './users-page.html',
  styleUrl: './users-page.scss',
})
export class UsersPage implements OnInit {
  @ViewChild('createFormDir') private createFormDirective!: FormGroupDirective;

  users: UserListItem[] = [];
  displayedColumns: string[] = ['email', 'roles'];

  form!: FormGroup;

  loading = false;
  saving = false;
  error: string | null = null;

  roles: string[] = ['Admin', 'Advisor'];

  hidePassword = true;

  constructor(
    private usersService: UsersService,
    private fb: FormBuilder,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.form = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required]],
      role: ['Advisor', [Validators.required]]
    });

    this.loadUsers();
  }

  loadUsers(): void {
    this.loading = true;
    this.error = null;

    this.usersService.getUsers().subscribe({
      next: (data) => {
        this.users = data;

        this.loading = false;
      },
      error: (err) => {
        console.log(err);
        this.error = "Failed to load users";

        this.loading = false;
      }
    });
  }


  resetForm(): void {
    this.createFormDirective.resetForm({
      email: '',
      password: '',
      role: 'Advisor'
    });
  }

  onCreate(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving = true;
    this.error = null;

    const value = this.form.value;
    const request: CreateUserRequest = {
      email: value.email,
      password: value.password,
      role: value.role
    };

    this.usersService.createUser(request).subscribe({
      next: () => {
        this.resetForm();
        this.loadUsers();

        this.saving = false;
      },
      error: (err) => {
        console.log(err);
        this.error = "Failed to create user";

        this.saving = false;
      }
    });
  }

  onBack(): void {
    this.router.navigate(['/clients']);
  }
}
