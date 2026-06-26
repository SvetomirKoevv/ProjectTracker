import { Routes } from '@angular/router';
import { ProjectDetail } from './projects/project-detail/project-detail';
import { ProjectList } from './projects/project-list/project-list';
import { ProjectCreate } from './projects/project-create/project-create';
import { TaskCreate } from './tasks/task-create/task-create';
import { TaskDetails } from './tasks/task-details/task-details';
import { ProjectUpdate } from './projects/project-update/project-update';
import { authGuard } from './guards/auth-guard';
import { Login } from './auth/login/login';
import { Register } from './auth/register/register';
import { Home } from './home/home';
import { TaskAssignees } from './tasks/task-assignees/task-assignees';
import { TeamCreate } from './teams/team-create/team-create';
import { TeamDetails } from './teams/team-details/team-details';
import { TeamMembers } from './teams/team-members/team-members';
import { TeamList } from './teams/team-list/team-list';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'projects', component: ProjectList, canActivate: [authGuard] },
  { path: 'projects/:id', component: ProjectDetail, canActivate: [authGuard] },
  { path: 'projects-create', component: ProjectCreate, canActivate: [authGuard] },
  { path: 'projects-update/:id', component: ProjectUpdate, canActivate: [authGuard] },
  { path: 'projects/:projectId/tasks/new', component: TaskCreate, canActivate: [authGuard] },
  { path: 'projects/:projectId/tasks/:taskId', component: TaskDetails, canActivate: [authGuard] },
  {
    path: 'projects/:projectId/tasks/:taskId/assignees',
    component: TaskAssignees,
    canActivate: [authGuard],
  },
  { path: 'teams-create', component: TeamCreate, canActivate: [authGuard] },
  { path: 'teams/:id', component: TeamDetails, canActivate: [authGuard] },
  { path: 'teams/:id/members', component: TeamMembers, canActivate: [authGuard] },
  { path: 'teams', component: TeamList, canActivate: [authGuard] },
  { path: 'login', component: Login },
  { path: 'register', component: Register },
];
