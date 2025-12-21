import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { FinTreeRoutingModule } from './fin-tree-routing.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { SharedModule } from '../../../Shared/shared.module';
import { NgSelectModule } from '@ng-select/ng-select';
import { NgxPaginationModule } from 'ngx-pagination';
import { ToastModule } from 'primeng/toast';
import { ClientsComponent } from './inputs/clients/clients.component';
import { AccountsComponent } from './inputs/accounts/accounts.component';
import { FetchInventoryComponent } from './action/fetch-inventory/fetch-inventory.component';
import { BankIndexComponent } from './action/bankActions/bank-index/bank-index.component';
import { NgbCollapseModule } from '@ng-bootstrap/ng-bootstrap';
import { IsTodayPipe } from '../../../Pipes/is-today.pipe';
import { AccountGuidanceComponent } from './inputs/account-guidance/account-guidance.component';
import { PurchasesMainComponent } from '../purchases/purchases-main/purchases-main.component';
import { StoresMainComponent } from '../stores-actions/stores-main/stores-main.component';
import { HrMainComponent } from '../staff/hr-main/hr-main.component';
import { MainSettingsMainComponent } from './inputs/main-settings-main/main-settings-main.component';

@NgModule({
  declarations: [
    ClientsComponent,
    AccountsComponent,
    FetchInventoryComponent,
    BankIndexComponent,
    IsTodayPipe,
    AccountGuidanceComponent,
    PurchasesMainComponent,
    StoresMainComponent,
    HrMainComponent,
    MainSettingsMainComponent,
  ],
  imports: [
    CommonModule,
    FinTreeRoutingModule,
    ReactiveFormsModule,
    FormsModule,
    SharedModule,
    NgSelectModule,
    NgxPaginationModule,
    ToastModule,
    NgbCollapseModule,
  ],
})
export class FinTreeModule {}
