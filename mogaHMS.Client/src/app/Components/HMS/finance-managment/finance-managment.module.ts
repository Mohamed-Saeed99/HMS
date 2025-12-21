import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { FinanceManagmentRoutingModule } from './finance-managment-routing.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { NgSelectComponent } from '@ng-select/ng-select';
import { NgxPaginationModule } from 'ngx-pagination';
import { ToastModule } from 'primeng/toast';
import { SharedModule } from '../../../Shared/shared.module';
import { AddNoticeComponent } from './add-notice/add-notice.component';
import { DiscountNoticeComponent } from './discount-notice/discount-notice.component';
import { RestrictionsComponent } from './entries/restrictions.component';
import { ExchangePremssionComponent } from './exchange-premssion/exchange-premssion.component';
import { FinanceMainComponent } from './finance-main/finance-main.component';
import { SupplyReceiptComponent } from './supply-receipt/supply-receipt.component';
import { TreasuryIndexComponent } from './treasury-index/treasury-index.component';

@NgModule({
  declarations: [
    AddNoticeComponent,
    DiscountNoticeComponent,
    RestrictionsComponent,
    ExchangePremssionComponent,
    FinanceMainComponent,
    SupplyReceiptComponent,
    TreasuryIndexComponent,
  ],
  imports: [
    CommonModule,
    FinanceManagmentRoutingModule,

    FormsModule,
    ReactiveFormsModule,
    NgxPaginationModule,
    ToastModule,
    SharedModule,
    NgbModule,
    NgSelectComponent,
  ],
})
export class FinanceManagmentModule {}
