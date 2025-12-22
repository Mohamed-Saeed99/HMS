import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { FormGroup } from '@angular/forms';
import { Patients } from '../../Models/HMS/patient';
import { PagingFilterModel } from '../../Models/Generics/PagingFilterModel';
import { PagedResponseModel } from '../../Models/Generics/PagedResponseModel';
import { ErrorResponseModel } from '../../Models/Generics/ErrorResponseModel';

@Injectable({
  providedIn: 'root',
})
export class AppointmentService {
  baseUrl = environment.baseUrl;
  constructor(private http: HttpClient) {}

  getAllAppointments(
    searchTerm: string,
    pageNumber: number,
    pageSize: number,
    sortBy = 'Id',
    sortDescending = 'true'
  ) {
    return this.http.get(
      this.baseUrl +
        `appointments?PageNumber=${pageNumber}&PageSize=${pageSize}&SortBy=${sortBy}&SortDescending=${sortDescending}&SearchTerm=${searchTerm}`
    );
  }

  getAppointmentById(id: number): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}appointments/${id}`);
  }

  createAppointment(appointment: any): Observable<ErrorResponseModel<string>> {
    return this.http.post<ErrorResponseModel<string>>(
      `${this.baseUrl}Appointments`,
      appointment
    );
  }
  editAppointment(
    id: number,
    appointment: any
  ): Observable<ErrorResponseModel<string>> {
    return this.http.put<ErrorResponseModel<string>>(
      `${this.baseUrl}appointments?id=${id}`,
      appointment
    );
  }
  checkInAppointment(id: number) {
    return this.http.post<ErrorResponseModel<string>>(
      `${this.baseUrl}appointments/${id}/check-in`,
      null,
      { responseType: 'json' }
    );
  }
  cmpleteAppointment(id: number) {
    return this.http.post<ErrorResponseModel<string>>(
      `${this.baseUrl}appointments/${id}/complete`,
      null,
      { responseType: 'json' }
    );
  }
  deleteAppointment(id: number): Observable<ErrorResponseModel<string>> {
    return this.http.post<ErrorResponseModel<string>>(
      `${this.baseUrl}appointments/${id}/cancel`,
      null,
      { responseType: 'json' }
    );
  }

  getAllShifts() {
    return this.http.get(`${this.baseUrl}appointments/all-shifts`);
  }
  getShiftById(id: number) {
    return this.http.get(`${this.baseUrl}appointments/shift-${id}`);
  }
  closeShift() {
    return this.http.post<any>(`${this.baseUrl}appointments/close-shift`, {});
  }

  getCounts(): Observable<any> {
    return this.http.get<PagedResponseModel<any>>(
      `${this.baseUrl}appointments/summary`
    );
  }
  //
  getClinics() {
    return this.http.get<any>(`${this.baseUrl}Clinics`);
  }
  //
  getServices(
    currentPage: number = 1,
    pageSize: number = 16,
    searchText: string = '',
    filterList: any = {}
  ) {
    const params = new HttpParams()
      .set('CurrentPage', currentPage.toString())
      .set('PageSize', pageSize.toString())
      .set('SearchText', searchText)
      .set('FilterList', JSON.stringify(filterList));

    return this.http.get<any>(`${this.baseUrl}medical-services`, { params });
  }

  GetMedicalService(pagingFilter: PagingFilterModel) {
    return this.http.post<any>(`${this.baseUrl}medical-services`, pagingFilter);
  }

  GetRadiologyBodyTypes() {
    return this.http.get<any>(
      `${this.baseUrl}MedicalService/GetRadiologyBodyTypes`
    );
  }

  addService(service: any) {
    return this.http.post<any>(`${this.baseUrl}medical-services`, service);
  }

  CreateRadiologyBodyType(service: any) {
    return this.http.post<any>(
      `${this.baseUrl}MedicalService/CreateRadiologyBodyType`,
      service
    );
  }

  editService(id: number, service: any) {
    return this.http.put<any>(`${this.baseUrl}medical-services/${id}`, service);
  }
  DeleteService(id: number, service: any) {
    return this.http.delete<any>(
      `${this.baseUrl}medical-services/${id}`,
      service
    );
  }
  //
  getWards() {
    return this.http.get<any>(`${this.baseUrl}Wards`);
  }
  getWardsById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Wards/${id}`);
  }
  addWard(ward: any) {
    return this.http.post<any>(`${this.baseUrl}Wards`, ward);
  }
  editWard(id: number, ward: any) {
    return this.http.put<any>(`${this.baseUrl}Wards/${id}`, ward);
  }
  deleteWard(id: number) {
    return this.http.delete<any>(`${this.baseUrl}Wards/${id}`);
  }
  //
  getRooms() {
    return this.http.get<any>(`${this.baseUrl}Rooms`);
  }
  getRoomsById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Rooms/${id}`);
  }
  addRoom(room: any) {
    return this.http.post<any>(`${this.baseUrl}Rooms`, room);
  }
  editRoom(id: number, room: any) {
    return this.http.put<any>(`${this.baseUrl}Rooms/${id}`, room);
  }
  deleteRoom(id: number) {
    return this.http.delete<any>(`${this.baseUrl}Rooms/${id}`);
  }
  //
  getBeds() {
    return this.http.get<any>(`${this.baseUrl}Beds`);
  }
  getBedsById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Beds/${id}`);
  }
  addBed(bed: any) {
    return this.http.post<any>(`${this.baseUrl}Beds`, bed);
  }
  editBed(id: number, bed: any) {
    return this.http.put<any>(`${this.baseUrl}Beds/${id}`, bed);
  }
  deleteBed(id: number) {
    return this.http.delete<any>(`${this.baseUrl}Beds/${id}`);
  }
}
