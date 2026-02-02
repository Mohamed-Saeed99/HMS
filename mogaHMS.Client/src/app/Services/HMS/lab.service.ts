import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { PagingFilterModel } from '../../Models/Generics/PagingFilterModel';
import { PagedResponseModel } from '../../Models/Generics/PagedResponseModel';

@Injectable({
  providedIn: 'root',
})
export class LabService {
  baseUrl = environment.baseUrl;

  constructor(private http: HttpClient) { }

  getLabOrders(pagingFilter: PagingFilterModel) {
    const url = `${this.baseUrl}lab-orders`;
    const params = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchTerm: pagingFilter.searchText || ''
    };
    console.log('Calling API URL:', url, params);
    return this.http.get<PagedResponseModel<any>>(url, { params });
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
