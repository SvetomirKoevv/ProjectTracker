import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { Team } from '../../models/team';
import { AsyncPipe } from '@angular/common';
import { Teams } from '../../services/teams';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-team-list',
  imports: [AsyncPipe, RouterLink],
  templateUrl: './team-list.html',
  styleUrl: './team-list.css',
})
export class TeamList implements OnInit {
  teams$!: Observable<Team[]>;

  constructor(private teamsService: Teams) {}

  ngOnInit(): void {
    this.teams$ = this.teamsService.getAll();
  }
}
