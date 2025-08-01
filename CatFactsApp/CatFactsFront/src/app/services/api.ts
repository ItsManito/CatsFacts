import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private apiUrl = 'http://localhost:5201/api'; 

  constructor(private http: HttpClient) {}

  search() {
    return this.http.get<{ fact: string; query: string; gifUrl: string }>(`${this.apiUrl}/search`);
  }

  getGif(query: string) {
    return this.http.get<{ gifUrl: string }>(`${this.apiUrl}/gif?query=${encodeURIComponent(query)}`);
  }

  getHistory() {
    return this.http.get<any[]>(`${this.apiUrl}/history`);
  }
}
