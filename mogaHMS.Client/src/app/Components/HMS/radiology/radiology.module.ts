import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { RadiologyRoutingModule } from './radiology-routing.module';
import { ListComponent } from './list/list.component';
import { AddComponent } from './add/add.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ToastModule } from 'primeng/toast';
import { SharedModule } from '../../../Shared/shared.module';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { NgxPaginationModule } from 'ngx-pagination';
import { PaymentMethodPipe } from '../../../Pipes/payment-method.pipe';

@NgModule({
  declarations: [ListComponent, AddComponent],
  imports: [
    CommonModule,
    RadiologyRoutingModule,

    ReactiveFormsModule,
    ToastModule,
    FormsModule,
    ReactiveFormsModule,
    NgxPaginationModule,
    ToastModule,
    SharedModule,
    NgbModule,
  ],
})
export class RadiologyModule {}
