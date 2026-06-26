import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';

import { TaskItem } from '../models/task-item.model';
import { environment } from '../environments/environment.development';

@Injectable({
  providedIn: 'root',
})
export class Tasks {
  private apiUrl = `${environment.apiUrl}/projects`;

  constructor(private http: HttpClient) {}

  getAllForProject(projectId: number): Observable<TaskItem[]> {
    return this.http.get<TaskItem[]>(`${this.apiUrl}/${projectId}/tasks`);
  }

  getById(projectId: number, id: number): Observable<TaskItem> {
    return this.http.get<TaskItem>(`${this.apiUrl}/${projectId}/tasks/${id}`);
  }

  create(projectId: number, task: Partial<TaskItem>): Observable<TaskItem> {
    return this.http.post<TaskItem>(`${this.apiUrl}/${projectId}/tasks`, task);
  }

  update(projectId: number, task: TaskItem): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${projectId}/tasks/${task.id}`, task);
  }

  delete(projectId: number, id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${projectId}/tasks/${id}`);
  }
}
