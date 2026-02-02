import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { PurchasesRoutingModule } from './purchases-routing.module';
import { OffersComponent } from './offers/offers.component';
import { PurchaseOrderComponent } from './purchase-order/purchase-order.component';
import { PurchaseRequestComponent } from './purchase-request/purchase-request.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { NgxPaginationModule } from 'ngx-pagination';
import { ToastModule } from 'primeng/toast';
import { SharedModule } from '../../../Shared/shared.module';
import { NgSelectComponent } from '@ng-select/ng-select';

@NgModule({
  declarations: [
    PurchaseRequestComponent,
    PurchaseOrderComponent,
    OffersComponent,
  ],
  imports: [
    CommonModule,
    PurchasesRoutingModule,

    FormsModule,
    ReactiveFormsModule,
    NgxPaginationModule,
    ToastModule,
    SharedModule,
    NgbModule,
    NgSelectComponent,
  ],
})
export class PurchasesModule {}
