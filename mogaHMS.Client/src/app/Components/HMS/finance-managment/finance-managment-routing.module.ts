import { authGuard } from './../../../Auth/auth.guard';
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { FinanceMainComponent } from './finance-main/finance-main.component';
import { TreasuryIndexComponent } from './treasury-index/treasury-index.component';
import { SupplyReceiptComponent } from './supply-receipt/supply-receipt.component';
import { ExchangePremssionComponent } from './exchange-premssion/exchange-premssion.component';
import { AddNoticeComponent } from './add-notice/add-notice.component';
import { DiscountNoticeComponent } from './discount-notice/discount-notice.component';
import { RestrictionsComponent } from './entries/restrictions.component';

const routes: Routes = [
  {
    path: '',
    component: FinanceMainComponent,
    canActivate: [authGuard],
    data: { pageName: 'FinanceManagment' },
    
  },
  {
    path: 'treasury-index',
    component: TreasuryIndexComponent,
    canActivate: [authGuard],
  },
  {
    path: 'treasury/supply-receipt',
    component: SupplyReceiptComponent,
    canActivate: [authGuard],
    data: { pageName: 'Treasury' },
  },
  {
    path: 'treasury/exchange-permission',
    component: ExchangePremssionComponent,
    canActivate: [authGuard],
    data: { pageName: 'Treasury' },
  },
  {
    path: 'add-notice',
    component: AddNoticeComponent,
    canActivate: [authGuard],
  },
  {
    path: 'deduct-notice',
    component: DiscountNoticeComponent,
    canActivate: [authGuard],
  },
  {
    path: 'journal-entries',
    component: RestrictionsComponent,
    canActivate: [authGuard],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class FinanceManagmentRoutingModule {}
