import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AsyncPipe } from '@angular/common';
import { Observable } from 'rxjs';

import { Projects } from '../../services/projects';
import { Project } from '../../models/project.model';

@Component({
  selector: 'app-project-detail',
  imports: [AsyncPipe, RouterLink],
  templateUrl: './project-detail.html',
  styleUrl: './project-detail.css',
})
export class ProjectDetail implements OnInit {
  project$!: Observable<Project>;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private service: Projects,
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.project$ = this.service.getById(id);
    console.log(this.project$);
  }

  getPriorityLabel(priority: number): string {
    return ['Low', 'Medium', 'High'][priority] ?? 'Unknown';
  }

  deleteProject(project: Project): void {
    if (!confirm(`Delete "${project.name}"? This can't be undone`)) {
      return;
    }

    this.service.delete(project.id).subscribe({
      next: () => {
        this.router.navigate(['/projects']);
      },
      error: (err) => {
        console.error('Error Deleting Project', err);
      },
    });
  }
}
