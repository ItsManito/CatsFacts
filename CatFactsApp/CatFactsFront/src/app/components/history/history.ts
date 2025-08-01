import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-history',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="history-container" *ngIf="history.length > 0; else noData">
  <table>
    <thead>
      <tr>
        <th>Fecha</th>
        <th>Dato</th>
        <th>Consulta</th>
        <th>GIF</th>
      </tr>
    </thead>
    <tbody>
      <tr *ngFor="let item of history">
        <td>{{ item.date | date:'short' }}</td>
        <td>{{ item.catFact }}</td>
        <td>{{ item.query }}</td>
        <td><img [src]="item.gifUrl" width="100" /></td>
      </tr>
    </tbody>
  </table>
</div>

<ng-template #noData>
  <p style="text-align: center;">No hay historial aún.</p>
</ng-template>
  `
})
export class HistoryComponent {
  history: any[] = [];

  constructor(private api: ApiService) {}

  ngOnInit() {
    this.api.getHistory().subscribe(data => {
      this.history = data;
    });
  }
}
