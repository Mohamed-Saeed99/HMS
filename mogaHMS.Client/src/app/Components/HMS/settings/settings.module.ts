import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { SettingsRoutingModule } from './settings-routing.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ToastModule } from 'primeng/toast';
import { NgxPaginationModule } from 'ngx-pagination';
import { PermissionsComponent } from './permissions/permissions.component';
import { AppsManagmementComponent } from './apps-managmement/apps-managmement.component';
import { NgSelectModule } from '@ng-select/ng-select';
import { SharedModule } from '../../../Shared/shared.module';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { DoctorsSettingsEditComponent } from './doctors-settings-edit/doctors-settings-edit.component';
import { DoctorsMedicalServiceComponent } from './doctors-settings/doctors-medical-service.component';
@NgModule({
  declarations: [
    PermissionsComponent,
    AppsManagmementComponent,
    DoctorsSettingsEditComponent,
    DoctorsMedicalServiceComponent,
  ],
  imports: [
    CommonModule,
    SettingsRoutingModule,
    ReactiveFormsModule,
    ToastModule,
    NgxPaginationModule,
    FormsModule,
    NgSelectModule,
    SharedModule,
    NgbModule,
  ],
})
export class SettingsModule {}
