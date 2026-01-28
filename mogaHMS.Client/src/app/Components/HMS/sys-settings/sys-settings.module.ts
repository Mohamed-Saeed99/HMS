import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { SysSettingsRoutingModule } from './sys-settings-routing.module';
import { BedsComponent } from './beds/beds.component';
import { DoctorsDepartmentsListComponent } from './doctors-departments-list/doctors-departments-list.component';
import { DoctorsListComponent } from './doctors-list/doctors-list.component';
import { FloorsComponent } from './floors/floors.component';
import { InsuranceFormComponent } from './insurance-form/insurance-form.component';
import { InsuranceListComponent } from './insurance-list/insurance-list.component';
import { ItemsComponent } from './items/items.component';
import { ItemsGroupComponent } from './items-group/items-group.component';
import { MainGroupComponent } from './main-group/main-group.component';
import { MedicalServicesListComponent } from './medical-services-list/medical-services-list.component';
import { ProvidersComponent } from './providers/providers.component';
import { RoomsComponent } from './rooms/rooms.component';
import { SettingsMainComponent } from './settings-main/settings-main.component';
import { StoresComponent } from './stores/stores.component';
import { StoresTypesComponent } from './stores-types/stores-types.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { NgSelectComponent } from '@ng-select/ng-select';
import { NgxPaginationModule } from 'ngx-pagination';
import { ToastModule } from 'primeng/toast';
import { SharedModule } from '../../../Shared/shared.module';
import { AccountTreeContainerComponent } from './account-tree-container/account-tree-container.component';
import { TreasuriesComponent } from './treasuries/treasuries.component';
import { BanksComponent } from './banks/banks.component';
import { UnitsComponent } from './units/units.component';
import { YearFinSettingsComponent } from './year-fin-settings/year-fin-settings.component';
import { CostCenterTreeContainerComponent } from './cost-center-tree-container/cost-center-tree-container.component';
import { BoxsComponent } from './boxs/boxs.component';
import { BasicDataComponent } from './basic-data/basic-data.component';

@NgModule({
  declarations: [
    BedsComponent,
    BoxsComponent,
    DoctorsDepartmentsListComponent,
    DoctorsListComponent,
    FloorsComponent,
    InsuranceFormComponent,
    InsuranceListComponent,
    ItemsComponent,
    ItemsGroupComponent,
    MainGroupComponent,
    MedicalServicesListComponent,
    ProvidersComponent,
    RoomsComponent,
    SettingsMainComponent,
    StoresComponent,
    StoresTypesComponent,
    UnitsComponent,
    AccountTreeContainerComponent,
    CostCenterTreeContainerComponent,
    TreasuriesComponent,
    BanksComponent,
    YearFinSettingsComponent,
    BasicDataComponent,
  ],
  imports: [
    CommonModule,
    SysSettingsRoutingModule,
    FormsModule,
    ReactiveFormsModule,
    NgxPaginationModule,
    ToastModule,
    SharedModule,
    NgbModule,
    NgSelectComponent,
  ],
})
export class SysSettingsModule {}
