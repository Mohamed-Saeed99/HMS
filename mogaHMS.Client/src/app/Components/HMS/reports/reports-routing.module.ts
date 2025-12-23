import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { authGuard } from '../../../Auth/auth.guard';
import { ReportManagmentComponent } from './report-managment/report-managment.component';
const routes: Routes = [
  {
    path: '',
    component: ReportManagmentComponent,
    canActivate: [authGuard],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class ReportsRoutingModule {}
