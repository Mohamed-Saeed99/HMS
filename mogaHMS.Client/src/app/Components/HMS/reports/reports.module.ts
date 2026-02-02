import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { ReportsRoutingModule } from './reports-routing.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';
import { ReportManagmentComponent } from './report-managment/report-managment.component';
import { GeneralReportsComponent } from './general-reports/general-reports.component';
import { FinanceReportsComponent } from './finance-reports/finance-reports.component';
import { HrReportsComponent } from './hr-reports/hr-reports.component';
import { PurchasesReportsComponent } from './purchases-reports/purchases-reports.component';
import { InventoryReportsComponent } from './inventory-reports/inventory-reports.component';
import { MedicalReportsComponent } from './medical-reports/medical-reports.component';
import { ChartModule } from 'angular-highcharts';
@NgModule({
  declarations: [
    ReportManagmentComponent,
    GeneralReportsComponent,
    FinanceReportsComponent,
    HrReportsComponent,
    PurchasesReportsComponent,
    InventoryReportsComponent,
    MedicalReportsComponent,
  ],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    NgSelectModule,
    ReportsRoutingModule,
    ChartModule,
  ],
})
export class ReportsModule {}
