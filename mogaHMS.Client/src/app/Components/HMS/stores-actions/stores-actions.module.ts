import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { StoresActionsRoutingModule } from './stores-actions-routing.module';
import { AddItemsComponent } from './add-items/add-items.component';
import { IssueItemsComponent } from './issue-items/issue-items.component';
import { IssueRequestComponent } from './issue-request/issue-request.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { NgSelectComponent } from '@ng-select/ng-select';
import { NgxPaginationModule } from 'ngx-pagination';
import { ToastModule } from 'primeng/toast';
import { SharedModule } from '../../../Shared/shared.module';
import { StockCountComponent } from './stock-count/stock-count.component';

@NgModule({
  declarations: [AddItemsComponent, IssueItemsComponent, IssueRequestComponent, StockCountComponent],
  imports: [
    CommonModule,
    StoresActionsRoutingModule,
    FormsModule,
    ReactiveFormsModule,
    NgxPaginationModule,
    ToastModule,
    SharedModule,
    NgbModule,
    NgSelectComponent,
  ],
})
export class StoresActionsModule {}
