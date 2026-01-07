import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { authGuard } from '../../../Auth/auth.guard';
import { AddItemsComponent } from './add-items/add-items.component';
import { IssueItemsComponent } from './issue-items/issue-items.component';
import { IssueRequestComponent } from './issue-request/issue-request.component';
import { StoresMainComponent } from './stores-main/stores-main.component';
import { StockCountComponent } from './stock-count/stock-count.component';

const routes: Routes = [
  {
    path: '',
    component: StoresMainComponent,
    canActivate: [authGuard],
  },
  {
    path: 'receive-vouchers',
    component: AddItemsComponent,
    canActivate: [authGuard],
    data: { pageName: 'ReceiveVouchers' },
  },
  {
    path: 'issue-requests',
    component: IssueRequestComponent,
    canActivate: [authGuard],
    data: { pageName: 'IssueRequests' },
  },
  {
    path: 'issue-vouchers',
    component: IssueItemsComponent,
    canActivate: [authGuard],
    data: { pageName: 'IssueVouchers' },
  },
  {
    path: 'stock-count',
    component: StockCountComponent,
    canActivate: [authGuard],
    data: { pageName: 'StockCounts' },
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class StoresActionsRoutingModule {}
