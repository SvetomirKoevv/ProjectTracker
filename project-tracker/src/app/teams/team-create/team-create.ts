import { Component } from '@angular/core';
import { Teams } from '../../services/teams';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-team-create',
  imports: [ReactiveFormsModule],
  templateUrl: './team-create.html',
  styleUrl: './team-create.css',
})
export class TeamCreate {
  form: FormGroup;
  submitting: boolean = false;
  error: string | null = null;

  constructor(
    private service: Teams,
    private fb: FormBuilder,
    private router: Router,
  ) {
    this.form = fb.group({
      name: ['', Validators.required],
    });
  }

  onSubmit() {
    if (this.form?.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.submitting = true;

    this.service.create(this.form.value).subscribe({
      next: (data) => {
        this.router.navigate([`/teams/${data.id}`]);
      },
      error: (err) => {
        this.error = err;
        this.submitting = false;
      },
    });
  }
}
