import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable, map, catchError, of } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ReportService {
  private baseUrl = `${environment.baseUrl}`;
  constructor(private http: HttpClient) {}

  getGeneralLedger(fromDate: string, toDate: string, accountId: number) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/accounts/${accountId}/ledger/?fromDate=${fromDate}&toDate=${toDate}`
    );
  }

  getStoreMovement(
    storeId: number,
    fromDate: string,
    toDate: string,
    mainGroupId: number,
    itemGroupId: number
  ) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/stores/${storeId}/movements?fromDate=${fromDate}&toDate=${toDate}&MainGroupId=${mainGroupId}&ItemGroupId=${itemGroupId}`
    );
  }

  getItemMovement(
    itemId: number,
    fromDate: string,
    toDate: string,
    storeId: number
  ) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/items/${itemId}/movements?FromDate=${fromDate}&ToDate=${toDate}&StoreId=${storeId}`
    );
  }
  getItemsOrderLimit(storeId: number) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/stores/${storeId}/items/order-limit`
    );
  }

  getStoreRate(storeId: number, fromDate: string, toDate: string) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/stores/${storeId}/rate?fromDate=${fromDate}&toDate=${toDate}`
    );
  }

  getIssue(storeId: number, type: string, fromDate: string, toDate: string) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/issue-items?StoreId=${storeId}&Type=${type}&FromDate=${fromDate}&ToDate=${toDate}`
    );
  }

  getInactiveItems() {
    return this.http.get<any>(`${this.baseUrl}Reports/inactive-items`);
  }

  getMostSellingItems(fromDate: string, toDate: string) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/items/most-selling?fromDate=${fromDate}&toDate=${toDate}`
    );
  }

  getTrialBalance(fromDate: string, toDate: string) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/accounts/trial-balance?fromDate=${fromDate}&toDate=${toDate}`
    );
  }

  // getProfits(year: number, month: number) {
  //   return this.http.get<any>(
  //     `${this.baseUrl}Reports/reports/profits?year=${year}&month=${month}`
  //   );
  // }

  // getLosses(year: number, month: number) {
  //   return this.http.get<any>(
  //     `${this.baseUrl}Reports/reports/losses?year=${year}&month=${month}`
  //   );
  // }
  getProfitLossReport(year: number, month: number) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/profit-losses?year=${year}&month=${month}`
    );
  }

  ///// employees slalary reports
  getEmployeeSalariesReport(month: number, year: number): Observable<any[]> {
    const url = `${this.baseUrl}Reports/reports/employee-salaries?month=${month}&year=${year}`;

    return this.http.get<{ isSuccess: boolean; result: any[] }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error('Error fetching employee salaries report', err);
        return of([]);
      })
    );
  }

  //tax and insurance report
  getEmployeeInsuranceTaxReport(): Observable<any[]> {
    const url = `${this.baseUrl}Reports/reports/employee-insurance-tax`;
    return this.http.get<{ isSuccess: boolean; result: any[] }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error('Error fetching employee insurance/tax report', err);
        return of([]);
      })
    );
  }

  getKPIReport(dateForm: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}Reports/kpi`, dateForm);
  }

  // employee ratings report
  getEmployeeRatingsReport(): Observable<any[]> {
    const url = `${this.baseUrl}Reports/reports/employee-ratings`;
    return this.http.get<{ isSuccess: boolean; result: any[] }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error('Error fetching employee ratings report', err);
        return of([]);
      })
    );
  }

  getCashFlowReport(year: string) {
    return this.http.get<any>(`${this.baseUrl}Reports/cash-flow?year=${year}`);
  }

  getCompanyPerformance(fromDate: string, toDate: string) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/accounts/company-performance?fromDate=${fromDate}&toDate=${toDate}`
    );
  }

  getBalanceSheetReport(fromDate: string, toDate: string) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/accounts/balance-sheet?fromDate=${fromDate}&toDate=${toDate}`
    );
  }

  getIncomeStatementReport(fromDate: string, toDate: string) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/accounts/income-statement?fromDate=${fromDate}&toDate=${toDate}`
    );
  }
  getFinancialAnalysisReport(fromDate: string, toDate: string) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/accounts/financial-analysis?fromDate=${fromDate}&toDate=${toDate}`
    );
  }

  getActiveSuppliers(formDate: any) {
    return this.http.post<any>(
      `${this.baseUrl}Reports/active-suppliers`,
      formDate
    );
  }

  getSupplierPerformanceReport(formDate: any) {
    return this.http.post<any>(
      `${this.baseUrl}Reports/supplier-performance`,
      formDate
    );
  }

  getOverDueCustomers(fromDate: string, toDate: string) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/overdue-customers?fromDate=${fromDate}&toDate=${toDate}`
    );
  }

  getAgingReport(fromDate: string, toDate: string, customerId: number) {
    return this.http.get<any>(
      `${this.baseUrl}Reports/debt-aging?fromDate=${fromDate}&toDate=${toDate}&customerId=${customerId}`
    );
  }

  //EmployeeTurnoverReport
  getEmployeeTurnoverReport(): Observable<any> {
    const url = `${this.baseUrl}Reports/reports/employee-turnover`;
    return this.http.get<{ isSuccess: boolean; result: any }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error('Error fetching employee turnover report', err);
        return of({ employees: [], turnoverRate: 0 });
      })
    );
  }

  // Employee Vacations Report
  getEmployeeVacationsReport(employeeName: string): Observable<any[]> {
    const url = `${
      this.baseUrl
    }Reports/reports/employee-vacations?employeeName=${encodeURIComponent(
      employeeName
    )}`;
    return this.http.get<{ isSuccess: boolean; result: any[] }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error('Error fetching employee vacations report', err);
        return of([]);
      })
    );
  }

  // Employee Punishments Report
  getEmployeePunishmentsReport(employeeName: string): Observable<any[]> {
    const url = `${
      this.baseUrl
    }Reports/reports/employee-punishments?employeeName=${encodeURIComponent(
      employeeName
    )}`;
    return this.http.get<{ isSuccess: boolean; result: any[] }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error('Error fetching employee punishments report', err);
        return of([]);
      })
    );
  }

  // Attendance Report by Month/Year
  getAttendanceReport(month: number, year: number): Observable<any[]> {
    const url = `${this.baseUrl}Reports/by-month-year?month=${month}&year=${year}`;
    return this.http.get<{ isSuccess: boolean; result: any[] }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error(
          `Error fetching attendance report for ${month}/${year}`,
          err
        );
        return of([]);
      })
    );
  }

  getManufacturingOrders(fromDate: string, toDate: string): Observable<any[]> {
    const url = `${this.baseUrl}Reports/manufacturing-orders?FromDate=${fromDate}&ToDate=${toDate}`;

    return this.http.get<{ isSuccess: boolean; result: any[] }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error(
          `Error fetching manufacturing orders between ${fromDate} and ${toDate}`,
          err
        );
        return of([]);
      })
    );
  }
  getMaterialConsumption(
    storeId: number,
    fromDate: string,
    toDate: string
  ): Observable<any[]> {
    const url = `${this.baseUrl}Reports/material-consumption?StoreId=${storeId}&FromDate=${fromDate}&ToDate=${toDate}`;

    return this.http.get<{ isSuccess: boolean; result: any[] }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error(
          `Error fetching material consumption for store ${storeId} between ${fromDate} and ${toDate}`,
          err
        );
        return of([]);
      })
    );
  }

  getManufacturingOperations(
    fromDate: string,
    toDate: string
  ): Observable<any[]> {
    const url = `${this.baseUrl}Reports/manufacturing-operations?FromDate=${fromDate}&ToDate=${toDate}`;

    return this.http.get<{ isSuccess: boolean; result: any[] }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error(
          `Error fetching manufacturing operations between ${fromDate} and ${toDate}`,
          err
        );
        return of([]);
      })
    );
  }
  getManufacturingOrderCost(
    fromDate: string,
    toDate: string
  ): Observable<any[]> {
    const url = `${this.baseUrl}Reports/manufacturing-order-cost?FromDate=${fromDate}&ToDate=${toDate}`;
    return this.http.get<{ isSuccess: boolean; result: any[] }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error(
          `Error fetching manufacturing order cost for order between ${fromDate} and ${toDate}`,
          err
        );
        return of([]);
      })
    );
  }
  getMaterialUsageCost(fromDate: string, toDate: string): Observable<any[]> {
    const url = `${this.baseUrl}Reports/material-usage-cost?FromDate=${fromDate}&ToDate=${toDate}`;
    return this.http.get<{ isSuccess: boolean; result: any[] }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error(
          `Error fetching material usage cost for order between ${fromDate} and ${toDate}`,
          err
        );
        return of([]);
      })
    );
  }
  getManufacturingWasteItems(
    fromDate: string,
    toDate: string
  ): Observable<any[]> {
    const url = `${this.baseUrl}Reports/material-loss?FromDate=${fromDate}&ToDate=${toDate}`;

    return this.http.get<{ isSuccess: boolean; result: any[] }>(url).pipe(
      map((res) => res.result),
      catchError((err) => {
        console.error(
          `Error fetching manufacturing waste items for order between ${fromDate} and ${toDate}`,
          err
        );
        return of([]);
      })
    );
  }
}
