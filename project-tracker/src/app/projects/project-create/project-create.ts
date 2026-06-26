import { Component, OnInit } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { Projects } from '../../services/projects';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import { Team } from '../../models/team';
import { Teams } from '../../services/teams';
import { AsyncPipe } from '@angular/common';

@Component({
  selector: 'app-project-create',
  imports: [ReactiveFormsModule, AsyncPipe],
  templateUrl: './project-create.html',
  styleUrl: './project-create.css',
})
export class ProjectCreate implements OnInit {
  form: FormGroup;
  teams$!: Observable<Team[]>;
  submitting: boolean = false;
  error: string | null = null;

  constructor(
    private fb: FormBuilder,
    private service: Projects,
    private router: Router,
    private teamsService: Teams,
  ) {
    this.form = this.fb.group({
      name: ['', Validators.required],
      description: ['', Validators.required],
      teamId: ['', Validators.required],
    });
  }

  ngOnInit(): void {
    this.teams$ = this.teamsService.getAll();
  }

  onSubmit(): void {
    if (this.form?.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting = true;

    const payload = {
      ...this.form.value,
      teamId: Number(this.form.value.teamId),
    };

    this.service.create(payload).subscribe({
      next: (createdProject) => {
        console.log(this.form.value);

        this.router.navigate(['/projects', createdProject.id]);
      },
      error: (err) => {
        this.error = 'Failed to create project!';
        this.submitting = false;
        console.error(err);
      },
    });
  }
}
