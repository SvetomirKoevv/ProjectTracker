import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Projects } from '../../services/projects';
import { Project } from '../../models/project.model';
import { AsyncPipe } from '@angular/common';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-project-update',
  imports: [ReactiveFormsModule, AsyncPipe],
  templateUrl: './project-update.html',
  styleUrl: './project-update.css',
})
export class ProjectUpdate implements OnInit {
  form: FormGroup;
  project$!: Observable<Project>;
  error: string | null = null;
  submitting: boolean = false;
  id: number = -1;

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private service: Projects,
  ) {
    this.form = fb.group({
      name: ['', Validators.required],
      description: ['', Validators.required],
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting = true;

    const updatedProject = {
      id: this.id,
      ...this.form.value,
    };

    this.service.update(this.id, updatedProject).subscribe({
      next: () => {
        this.router.navigate(['/projects', this.id]);
      },
      error: (err) => {
        this.error = 'Failed to update project.';
        this.submitting = false;
        console.error(err);
      },
    });
  }

  ngOnInit(): void {
    this.id = Number(this.route.snapshot.paramMap.get('id'));

    this.service.getById(this.id).subscribe({
      next: (project) => {
        this.form.patchValue({
          name: project.name,
          description: project.description,
        });
      },
      error: (err) => {
        this.error = 'Failed to load project.';
        console.error(err);
      },
    });
  }
}
