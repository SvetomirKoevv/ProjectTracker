import { Component } from '@angular/core';
import { Auth } from '../services/auth';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  constructor(private authService: Auth) {}

  get isLoggedIn(): boolean {
    return this.authService.isLoggedIn();
  }
}
