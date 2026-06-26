import { Injectable } from '@angular/core';
import { environment } from '../environments/environment.development';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Team } from '../models/team';
import { User } from '../models/user';

@Injectable({
  providedIn: 'root',
})
export class Teams {
  apiUrl: string = `${environment.apiUrl}/teams`;

  constructor(private http: HttpClient) {}

  getNonMembers(teamId: number): Observable<User[]> {
    return this.http.get<User[]>(`${this.apiUrl}/${teamId}/non-members`);
  }

  addMember(teamId: number, userId: number): Observable<Team> {
    return this.http.post<Team>(`${this.apiUrl}/${teamId}/members/${userId}`, {});
  }

  removeMember(teamId: number, userId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${teamId}/members/${userId}`);
  }

  getAll(): Observable<Team[]> {
    return this.http.get<Team[]>(this.apiUrl);
  }

  getById(id: number): Observable<Team> {
    return this.http.get<Team>(`${this.apiUrl}/${id}`);
  }

  create(team: Team): Observable<Team> {
    return this.http.post<Team>(this.apiUrl, team);
  }

  delete(id: number): Observable<Team> {
    return this.http.delete<Team>(`${this.apiUrl}/${id}`);
  }

  assignMember(id: number, userId: number): Observable<Team> {
    return this.http.post<Team>(`${this.apiUrl}/members`, { userId: userId });
  }
}
