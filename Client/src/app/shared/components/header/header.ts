import { Component, Input } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-header',
  styleUrl: './header.scss',
  templateUrl: './header.html',
})
export class Header {
  @Input() postCount: number = 0;
  @Input() projectCount: number = 0;

  isSocialsOpen: boolean = false;
}
