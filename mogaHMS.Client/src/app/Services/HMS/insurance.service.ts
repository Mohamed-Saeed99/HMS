import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient, HttpParams } from '@angular/common/http';
import { InsuranceCompany } from '../../Models/HMS/insurance';
import { Observable } from 'rxjs';
import { ErrorResponseModel } from '../../Models/Generics/ErrorResponseModel';
import { PagingFilterModel } from '../../Models/Generics/PagingFilterModel';

@Injectable({
  providedIn: 'root'
})
export class InsuranceService {
  baseUrl = environment.baseUrl;
  constructor(private http: HttpClient) { }

  getAllInsurances(pagingFilter: any = {}) {
    const params = {
      PageNumber: pagingFilter.currentPage?.toString(),
      PageSize: pagingFilter.pageSize?.toString(),
      SearchTerm: pagingFilter.searchTerm || '',
      SortBy: pagingFilter.sortBy || '',
      SortDescending: pagingFilter.sortDescending?.toString() || 'false'
    };
    console.log('Calling InsuranceCompanies API with params:', params);
    return this.http.get<any>(`${this.baseUrl}InsuranceCompanies`, { params });
  }


  getInsuranceById(id: number): Observable<InsuranceCompany> {
    return this.http.get<InsuranceCompany>(`${this.baseUrl}InsuranceCompanies/${id}`);
  }
  addInsurance(insurance: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}InsuranceCompanies`, insurance);
  }

  updateInsurance(insuranceId, insurance: any): Observable<InsuranceCompany> {
    return this.http.put<InsuranceCompany>(`${this.baseUrl}InsuranceCompanies/${insuranceId}`, insurance);
  }
  deleteInsurance(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}InsuranceCompanies/${id}`);
  }
}
