import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { TaskItem } from '../../models/task-item.model';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { routes } from '../../app.routes';
import { AsyncPipe, DatePipe } from '@angular/common';
import { Tasks } from '../../services/tasks';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-task-details',
  imports: [AsyncPipe, RouterLink, DatePipe],
  templateUrl: './task-details.html',
  styleUrl: './task-details.css',
})
export class TaskDetails implements OnInit {
  selectedAssigneeIds: any;
  toggleAssignee(arg0: number, $event: Event) {
    throw new Error('Method not implemented.');
  }
  task$: Observable<TaskItem> | null = null;

  id: number = -1;
  projectId: number = -1;
  idError: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private service: Tasks,
    private cdf: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.id = Number(this.route.snapshot.paramMap.get('taskId'));
    this.projectId = Number(this.route.snapshot.paramMap.get('projectId'));

    if (this.id == -1 || isNaN(this.id) || this.projectId == -1 || isNaN(this.projectId)) {
      this.idError = 'Task wasnt found';
    }

    this.task$ = this.service.getById(this.projectId, this.id);
  }

  getPriority(i: number) {
    return ['Low', 'Medium', 'High'][i] ?? 'Unknown';
  }

  markComplete(task: TaskItem): void {
    const completedTask = { ...task, isCompleted: true };

    this.service.update(this.projectId, completedTask).subscribe({
      next: () => {
        this.task$ = this.service.getById(this.projectId, task.id);
        this.cdf.detectChanges();
      },
      error: (err) => {
        console.error('update failed', err);
      },
    });
  }

  deleteTask(task: TaskItem): void {
    if (!confirm(`Delete "${task.title}"? This can't be undone!`)) {
      return;
    }

    this.service.delete(this.projectId, task.id).subscribe({
      next: () => {
        this.router.navigate(['/projects', this.projectId]);
      },
      error: (err) => {
        console.error('delete failed', err);
      },
    });
  }
}
