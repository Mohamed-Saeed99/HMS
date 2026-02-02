import { animate, style, transition, trigger } from '@angular/animations';
import { Component } from '@angular/core';
import { AuthService } from '../../../../Auth/auth.service';

@Component({
  selector: 'app-finance-main',
  templateUrl: './finance-main.component.html',
  styleUrl: './finance-main.component.css',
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
export class FinanceMainComponent {
  constructor(public auth: AuthService) {}
}
