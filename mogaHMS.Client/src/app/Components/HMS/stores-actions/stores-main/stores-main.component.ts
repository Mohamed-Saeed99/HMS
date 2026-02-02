import { trigger, transition, style, animate } from '@angular/animations';
import { Component } from '@angular/core';
import { AuthService } from '../../../../Auth/auth.service';

@Component({
  selector: 'app-stores-main',
  templateUrl: './stores-main.component.html',
  styleUrl: './stores-main.component.css',
  animations: [
    trigger('fadeIn', [
      transition(':enter', [
        style({ opacity: 0 }),
        animate('200ms ease-in', style({ opacity: 1 })),
      ]),
      transition(':leave', [animate('200ms ease-out', style({ opacity: 0 }))]),
    ]),
  ],
})
export class StoresMainComponent {
  constructor(public auth: AuthService) {}
}
