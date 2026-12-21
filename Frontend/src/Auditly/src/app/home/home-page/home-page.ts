import { ChangeDetectionStrategy, Component } from '@angular/core';
import { AuthBackground } from '../../shared/auth-background/auth-background';

@Component({
  selector: 'app-home-page',
  imports: [AuthBackground],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './home-page.html',
  styleUrl: './home-page.css',
})
export class HomePage {}
