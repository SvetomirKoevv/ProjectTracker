import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Teams } from '../../services/teams';
import { Observable } from 'rxjs';
import { User } from '../../models/user';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AsyncPipe } from '@angular/common';

@Component({
  selector: 'app-team-members',
  imports: [AsyncPipe, RouterLink],
  templateUrl: './team-members.html',
  styleUrl: './team-members.css',
})
export class TeamMembers implements OnInit {
  users$!: Observable<User[]>;
  id: number = -1;
  addingUserId: number | null = null;
  error: string | null = null;

  constructor(
    private teamsService: Teams,
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef,
  ) {
    this.id = Number(route.snapshot.paramMap.get('id'));
  }

  ngOnInit(): void {
    this.id = Number(this.route.snapshot.paramMap.get('id'));
    this.loadNonMembers();
  }

  loadNonMembers(): void {
    this.users$ = this.teamsService.getNonMembers(this.id);
    this.cdr.detectChanges();
  }

  addMember(userId: number): void {
    this.addingUserId = userId;

    this.teamsService.addMember(this.id, userId).subscribe({
      next: () => {
        this.addingUserId = null;
        this.loadNonMembers();
      },
      error: (err) => {
        this.error = 'Failed to add member.';
        this.addingUserId = null;
        console.error(err);
      },
    });
  }
}
