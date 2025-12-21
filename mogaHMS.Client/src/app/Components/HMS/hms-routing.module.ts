import { SysSettingsModule } from './sys-settings/sys-settings.module';
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { authGuard } from '../../Auth/auth.guard';
import { HomeComponent } from './dashboard/home/home.component';
import { HmsLayoutComponent } from './hms-layout.component';

const routes: Routes = [
  {
    path: '',
    component: HmsLayoutComponent,
    canActivate: [authGuard],
    children: [
      { path: 'home', component: HomeComponent },
      {
        path: 'patients',
        loadChildren: () =>
          import('./patients/patients.module').then((m) => m.PatientsModule),
      },
      {
        path: 'admissions',
        loadChildren: () =>
          import('./admissions/admissions.module').then(
            (m) => m.AdmissionsModule
          ),
      },
      {
        path: 'staff',
        loadChildren: () =>
          import('./staff/staff.module').then((m) => m.StaffModule),
      },
      {
        path: 'appointments',
        loadChildren: () =>
          import('./appointments/appointments.module').then(
            (m) => m.AppointmentsModule
          ),
      },
      {
        path: 'emergency',
        loadChildren: () =>
          import('./emergency/emergency.module').then((m) => m.EmergencyModule),
      },
      {
        path: 'radiology',
        loadChildren: () =>
          import('./radiology/radiology.module').then((m) => m.RadiologyModule),
      },
      {
        path: 'lab',
        loadChildren: () => import('./lab/lab.module').then((m) => m.LabModule),
      },
      {
        path: 'purchases',
        loadChildren: () =>
          import('./purchases/purchases.module').then((m) => m.PurchasesModule),
      },
      {
        path: 'stores-actions',
        loadChildren: () =>
          import('./stores-actions/stores-actions.module').then(
            (m) => m.StoresActionsModule
          ),
      },
      {
        path: 'finance-managment',
        loadChildren: () =>
          import('./finance-managment/finance-managment.module').then(
            (m) => m.FinanceManagmentModule
          ),
      },
      {
        path: 'system-settings',
        loadChildren: () =>
          import('./sys-settings/sys-settings.module').then(
            (m) => m.SysSettingsModule
          ),
      },
      {
        path: 'insurance',
        loadChildren: () =>
          import('./insurance/insurance.module').then((m) => m.InsuranceModule),
      },
      {
        path: 'pharmacy',
        loadChildren: () =>
          import('./pharmacy/pharmacy.module').then((m) => m.PharmacyModule),
      },
      {
        path: 'financial',
        loadChildren: () =>
          import('./financial/financial.module').then((m) => m.FinancialModule),
      },
      {
        path: 'reports',
        loadChildren: () =>
          import('./reports/reports.module').then((m) => m.ReportsModule),
      },
      {
        path: 'settings',
        loadChildren: () =>
          import('./settings/settings.module').then((m) => m.SettingsModule),
      },
      {
        path: 'fin-tree',
        loadChildren: () =>
          import('./fin-tree/fin-tree.module').then((m) => m.FinTreeModule),
      },
      { path: '**', redirectTo: 'home' },
      { path: '', redirectTo: 'home', pathMatch: 'full' },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class HmsRoutingModule {}
