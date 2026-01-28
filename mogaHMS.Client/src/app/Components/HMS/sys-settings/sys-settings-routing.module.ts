import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SettingsMainComponent } from './settings-main/settings-main.component';
import { InsuranceListComponent } from './insurance-list/insurance-list.component';
import { InsuranceFormComponent } from './insurance-form/insurance-form.component';
import { ProvidersComponent } from './providers/providers.component';
import { DoctorsDepartmentsListComponent } from './doctors-departments-list/doctors-departments-list.component';
import { MedicalServicesListComponent } from './medical-services-list/medical-services-list.component';
import { DoctorsListComponent } from './doctors-list/doctors-list.component';
import { DoctorsSettingsEditComponent } from '../settings/doctors-settings-edit/doctors-settings-edit.component';
import { FloorsComponent } from './floors/floors.component';
import { RoomsComponent } from './rooms/rooms.component';
import { BedsComponent } from './beds/beds.component';
import { MainGroupComponent } from './main-group/main-group.component';
import { ItemsGroupComponent } from './items-group/items-group.component';
import { ItemsComponent } from './items/items.component';
import { StoresTypesComponent } from './stores-types/stores-types.component';
import { StoresComponent } from './stores/stores.component';
import { AccountTreeContainerComponent } from './account-tree-container/account-tree-container.component';
import { UnitsComponent } from './units/units.component';
import { TreasuriesComponent } from './treasuries/treasuries.component';
import { BoxsComponent } from './boxs/boxs.component';
import { BanksComponent } from './banks/banks.component';
import { YearFinSettingsComponent } from './year-fin-settings/year-fin-settings.component';
import { CostCenterTreeContainerComponent } from './cost-center-tree-container/cost-center-tree-container.component';
import { authGuard } from '../../../Auth/auth.guard';
import { AppsManagmementComponent } from '../settings/apps-managmement/apps-managmement.component';
import { BasicDataComponent } from './basic-data/basic-data.component';

const routes: Routes = [
  { path: '', component: SettingsMainComponent },
  { path: 'insurance-companies', component: InsuranceListComponent },
  {
    path: 'insurance-companies/add-company',
    component: InsuranceFormComponent,
  },
  {
    path: 'insurance-companies/add-company/:id',
    component: InsuranceFormComponent,
  },
  {
    path: 'apps-management',
    component: AppsManagmementComponent,
    canActivate: [authGuard],
    data: { pageName: 'AppsManagement' },
  },
  { path: 'suppliers', component: ProvidersComponent },
  { path: 'medical-departments', component: DoctorsDepartmentsListComponent },
  { path: 'medical-services', component: MedicalServicesListComponent },
  { path: 'doctors', component: DoctorsListComponent },
  { path: 'doctors/add-doctor', component: DoctorsSettingsEditComponent },
  { path: 'floors', component: FloorsComponent },
  { path: 'rooms', component: RoomsComponent },
  { path: 'beds', component: BedsComponent },
  { path: 'main-groups', component: MainGroupComponent },
  { path: 'item-groups', component: ItemsGroupComponent },
  { path: 'items', component: ItemsComponent },
  { path: 'units', component: UnitsComponent },
  { path: 'store-types', component: StoresTypesComponent },
  { path: 'stores', component: StoresComponent },
  { path: 'chart-of-accounts', component: AccountTreeContainerComponent },
  {
    path: 'treasuries',
    component: BoxsComponent,
  },
  { path: 'banks', component: BanksComponent },
  { path: 'fiscal-years', component: YearFinSettingsComponent },
  { path: 'cost-centers', component: CostCenterTreeContainerComponent },
  { path: 'basic-data', component: BasicDataComponent },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class SysSettingsRoutingModule {}
