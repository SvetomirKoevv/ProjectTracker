import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Tasks } from '../../services/tasks';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { Observable } from 'rxjs';
import { Projects } from '../../services/projects';
import { Project } from '../../models/project.model';
import { AsyncPipe } from '@angular/common';

@Component({
  selector: 'app-task-create',
  imports: [ReactiveFormsModule, AsyncPipe],
  templateUrl: './task-create.html',
  styleUrl: './task-create.css',
})
export class TaskCreate implements OnInit {
  id: number = -1;
  form: FormGroup;

  project$!: Observable<Project>;

  idError: string | null = null;
  formError: string | null = null;
  submitting: boolean = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private service: Tasks,
    private fb: FormBuilder,
    private projectsService: Projects,
  ) {
    this.form = fb.group({
      title: ['', Validators.required],
      dueDate: ['', Validators.required],
      priority: ['', Validators.required],
      assigneeIds: [[]],
    });
  }

  ngOnInit(): void {
    this.id = Number(this.route.snapshot.paramMap.get('projectId'));
    if (this.id == -1 || isNaN(this.id)) {
      this.idError = 'Invalid Project Id';
    }
    this.project$ = this.projectsService.getById(this.id);
  }

  toggleAssignee(userId: number, event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    const current: number[] = this.form.value.assigneeIds ?? [];

    if (checked) {
      this.form.patchValue({ assigneeIds: [...current, userId] });
    } else {
      this.form.patchValue({ assigneeIds: current.filter((id) => id !== userId) });
    }
  }

  onSubmit(): void {
    if (this.idError) return;

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting = true;
    const payload = {
      ...this.form.value,
      priority: Number(this.form.value.priority),
    };

    this.service.create(this.id, payload).subscribe({
      next: (createdTask) => {
        this.router.navigate(['/projects', createdTask.projectId]);
      },
      error: (err) => {
        console.error(err);
        this.submitting = false;
        this.formError = 'Error saving task';
      },
    });
  }
}
