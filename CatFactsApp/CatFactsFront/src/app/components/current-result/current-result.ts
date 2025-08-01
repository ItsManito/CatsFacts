import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-current-result',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div *ngIf="fact" class="wrapper">
  <div class="content">
    <img [src]="gifUrl" width="250" />
    <div>
      <p class="fact">{{ fact }}</p>
      <button (click)="refreshGif()">Actualizar solo GIF</button>
    </div>
  </div>
</div>
  `
})
export class CurrentResultComponent implements OnInit {
  fact = '';
  query = '';
  gifUrl = '';

  constructor(private api: ApiService) {}

  ngOnInit() {
    this.api.search().subscribe(data => {
      this.fact = data.fact;
      this.query = data.query;
      this.gifUrl = data.gifUrl;
    });
  }

  refreshGif() {
    this.api.getGif(this.query).subscribe(data => {
      this.gifUrl = data.gifUrl;
    });
  }
}
