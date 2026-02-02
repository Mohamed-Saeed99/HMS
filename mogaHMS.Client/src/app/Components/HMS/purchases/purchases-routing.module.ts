import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { authGuard } from '../../../Auth/auth.guard';
import { OffersComponent } from './offers/offers.component';
import { PurchaseOrderComponent } from './purchase-order/purchase-order.component';
import { PurchaseRequestComponent } from './purchase-request/purchase-request.component';
import { PurchasesMainComponent } from './purchases-main/purchases-main.component';

const routes: Routes = [
  {
    path: '',
    component: PurchasesMainComponent,
    canActivate: [authGuard],
    data: { pageName: 'Purchases' },
  },
  {
    path: 'purchase-requests',
    component: PurchaseRequestComponent,
    canActivate: [authGuard],
    data: { pageName: 'PurchaseRequest' },
  },
  {
    path: 'purchase-orders',
    component: PurchaseOrderComponent,
    canActivate: [authGuard],
    data: { pageName: 'PurchaseOrder' },
  },
  {
    path: 'price-quotes',
    component: OffersComponent,
    canActivate: [authGuard],
    data: { pageName: 'Offers' },
  },
  {
    path: 'purchase-request',
    component: PurchaseRequestComponent,
    canActivate: [authGuard],
    data: { pageName: 'PurchaseRequest' },
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class PurchasesRoutingModule { }
