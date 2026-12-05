import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Header } from '../header/header';
import { Footer } from '../footer/footer';

@Component({
  standalone: true,
  selector: 'app-commingsoon',
  imports: [RouterLink, Header, Footer],
  templateUrl: './commingsoon.html',
  styleUrl: './commingsoon.css',
})
export class Commingsoon {}
