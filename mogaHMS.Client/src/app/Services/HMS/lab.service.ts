import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class LabService {
  baseUrl = environment.baseUrl;

  constructor(private http: HttpClient) {}

  getLabOrders() {
    return this.http.get<any>(`${this.baseUrl}lab-orders`);
  }
  getLabOrderById(id: number) {
    return this.http.get<any>(`${this.baseUrl}lab-orders/${id}`);
  }
  addLabOrder(request: any) {
    return this.http.post<any>(`${this.baseUrl}lab-orders`, request);
  }
  checkIn(id: number) {
    return this.http.put<any>(`${this.baseUrl}lab-orders/${id}/check-in`, {});
  }
  analyse(id: number) {
    return this.http.put<any>(`${this.baseUrl}lab-orders/${id}/analyse`, {});
  }
  complete(id: number) {
    return this.http.put<any>(`${this.baseUrl}lab-orders/${id}/complete`, {});
  }
  cancel(id: number, request) {
    return this.http.put<any>(
      `${this.baseUrl}lab-orders/${id}/cancel`,
      request
    );
  }
  addResults(id: number, request) {
    return this.http.post<any>(
      `${this.baseUrl}lab-orders/${id}/results`,
      request
    );
  }
}
