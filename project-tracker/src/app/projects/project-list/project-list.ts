import { Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ChangeDetectorRef } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { Observable } from 'rxjs';

import { Project } from '../../models/project.model';
import { Projects } from '../../services/projects';

@Component({
  selector: 'app-project-list',
  imports: [RouterLink, AsyncPipe],
  templateUrl: './project-list.html',
  styleUrl: './project-list.css',
})
export class ProjectList implements OnInit {
  projects$!: Observable<Project[]>;

  constructor(private service: Projects) {}

  ngOnInit(): void {
    this.projects$ = this.service.getAll();
  }
}
