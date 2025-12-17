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
    return this.http.get(`${this.baseUrl}radiology`);
  }
  getRadiologyOrderById(id: number) {
    return this.http.get(`${this.baseUrl}radiology/${id}`);
  }
  checkIn(id: number) {
    return this.http.put(`${this.baseUrl}radiology/${id}/check-in`, {});
  }
  analyse(id: number) {
    return this.http.put(`${this.baseUrl}radiology/${id}/analyse`, {});
  }
  complete(id: number) {
    return this.http.put(`${this.baseUrl}radiology/${id}/complete`, {});
  }
  cancel(id: number, request: any) {
    return this.http.put(`${this.baseUrl}radiology/${id}/cancel`, request);
  }
  addResults(id: number, request) {
    return this.http.post(`${this.baseUrl}radiology/${id}/results`, request);
  }
}
