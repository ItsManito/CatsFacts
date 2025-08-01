import { Component } from '@angular/core';
import { HistoryComponent } from "../history/history";
import { CurrentResultComponent } from "../current-result/current-result";
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-tabs',
  standalone: true,
  imports: [CommonModule, HistoryComponent, CurrentResultComponent],
  template: `
        <div class="tabs-wrapper">
  <div class="tabs-buttons">
    <button (click)="active = 'result'" [class.active]="active === 'result'">Resultado actual</button>
    <button (click)="active = 'history'" [class.active]="active === 'history'">Historial</button>
  </div>

  <div *ngIf="active === 'result'">
    <app-current-result></app-current-result>
  </div>

  <div *ngIf="active === 'history'">
    <app-history></app-history>
  </div>
</div>
  `
})
export class Tabs {
  constructor() {
    console.log('Tabs cargado correctamente');
  }
  active: 'result' | 'history' = 'result';
}
