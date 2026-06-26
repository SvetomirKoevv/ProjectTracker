import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { Team } from '../../models/team';
import { Teams } from '../../services/teams';
import { AsyncPipe } from '@angular/common';
import { User } from '../../models/user';

@Component({
  selector: 'app-team-details',
  imports: [AsyncPipe, RouterLink],
  templateUrl: './team-details.html',
  styleUrl: './team-details.css',
})
export class TeamDetails implements OnInit {
  private id: number = -1;
  team$!: Observable<Team>;

  constructor(
    private route: ActivatedRoute,
    private teamsService: Teams,
    private router: Router,
    private cdr: ChangeDetectorRef,
  ) {
    this.id = Number(this.route.snapshot.paramMap.get('id'));
  }
  ngOnInit(): void {
    this.team$ = this.teamsService.getById(this.id);
  }
  deleteTeam(team: Team): void {
    if (!confirm(`Delete "${team.name}"? This can't be undone.`)) {
      return;
    }

    this.teamsService.delete(team.id).subscribe({
      next: () => {
        this.router.navigate(['/teams']);
      },
      error: (err) => console.error('delete failed', err),
    });
  }

  removeMember(user: User): void {
    if (!confirm(`Remove ${user.username} from this team?`)) {
      return;
    }

    this.teamsService.removeMember(this.id, user.id).subscribe({
      next: () => {
        this.loadTeam();
      },
      error: (err) => console.error('remove failed', err),
    });
  }

  loadTeam(): void {
    this.team$ = this.teamsService.getById(this.id);
    this.cdr.detectChanges();
  }
}
