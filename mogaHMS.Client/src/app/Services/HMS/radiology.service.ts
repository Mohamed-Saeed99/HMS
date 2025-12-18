import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root',
})
export class RadiologyService {
  baseUrl = environment.baseUrl;

  constructor(private http: HttpClient) {}

  getRadiologyOrders() {
    return this.http.get(`${this.baseUrl}radiology-orders`);
  }
  getRadiologyOrderById(id: number) {
    return this.http.get(`${this.baseUrl}radiology-orders/${id}`);
  }
  addRadiologyOrder(request: any) {
    return this.http.post<any>(`${this.baseUrl}radiology-orders`, request);
  }
  checkIn(id: number) {
    return this.http.put(`${this.baseUrl}radiology-orders/${id}/check-in`, {});
  }
  analyse(id: number) {
    return this.http.put(`${this.baseUrl}radiology-orders/${id}/analyse`, {});
  }
  complete(id: number) {
    return this.http.put(`${this.baseUrl}radiology-orders/${id}/complete`, {});
  }
  cancel(id: number, request: any) {
    return this.http.put(
      `${this.baseUrl}radiology-orders/${id}/cancel`,
      request
    );
  }
  addResults(id: number, request) {
    return this.http.post(
      `${this.baseUrl}radiology-orders/${id}/results`,
      request
    );
  }
}
