import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class CalculatorService {
  private readonly baseUrl = 'http://localhost:5279/api/calculator';

  constructor(private http: HttpClient) {}

  add(start: number, amount: number): Observable<number> {
    return this.http.get<number>(`${this.baseUrl}/add`, {
      params: new HttpParams().set('start', start).set('amount', amount)
    });
  }

  subtract(start: number, amount: number): Observable<number> {
    return this.http.get<number>(`${this.baseUrl}/subtract`, {
      params: new HttpParams().set('start', start).set('amount', amount)
    });
  }
}
