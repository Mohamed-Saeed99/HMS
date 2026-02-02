import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ItemsComponent } from '../sys-settings/items/items.component';
import { ItemsGroupComponent } from '../sys-settings/items-group/items-group.component';
import { MainGroupComponent } from '../sys-settings/main-group/main-group.component';
import { ClientsComponent } from './inputs/clients/clients.component';
import { BoxsComponent } from '../sys-settings/boxs/boxs.component';
import { BanksComponent } from '../sys-settings/banks/banks.component';
import { AccountsComponent } from './inputs/accounts/accounts.component';
import { FetchInventoryComponent } from './action/fetch-inventory/fetch-inventory.component';
import { SupplyReceiptComponent } from '../finance-managment/supply-receipt/supply-receipt.component';
import { BankIndexComponent } from './action/bankActions/bank-index/bank-index.component';
import { TreasuriesComponent } from '../sys-settings/treasuries/treasuries.component';
import { StoresComponent } from '../sys-settings/stores/stores.component';
import { StoresTypesComponent } from '../sys-settings/stores-types/stores-types.component';
import { UnitsComponent } from '../sys-settings/units/units.component';
import { authGuard } from '../../../Auth/auth.guard';
import { AccountGuidanceComponent } from './inputs/account-guidance/account-guidance.component';

const routes: Routes = [
  {
    path: 'items',
    component: ItemsComponent,
    canActivate: [authGuard],
    data: { pageName: 'Items' },
  },
  {
    path: 'items-group',
    component: ItemsGroupComponent,
    canActivate: [authGuard],
    data: { pageName: 'ItemsGroup' },
  },
  {
    path: 'main-groups',
    component: MainGroupComponent,
    canActivate: [authGuard],
    data: { pageName: 'MainGroups' },
  },
  {
    path: 'units',
    component: UnitsComponent,
    canActivate: [authGuard],
    data: { pageName: 'Units' },
  },
  {
    path: 'clients',
    component: ClientsComponent,
    canActivate: [authGuard],
    data: { pageName: 'Clients' },
  },
  {
    path: 'boxes',
    component: BoxsComponent,
    canActivate: [authGuard],
    data: { pageName: 'Boxes' },
  },
  {
    path: 'stores',
    component: StoresComponent,
    canActivate: [authGuard],
    data: { pageName: 'Stores' },
  },
  {
    path: 'stores-types',
    component: StoresTypesComponent,
    canActivate: [authGuard],
    data: { pageName: 'StoreTypes' },
  },
  {
    path: 'banks',
    component: BanksComponent,
    canActivate: [authGuard],
    data: { pageName: 'Banks' },
  },
  {
    path: 'accounts',
    component: AccountsComponent,
    canActivate: [authGuard],
    data: { pageName: 'Accounts' },
  },
  {
    path: 'treasuries',
    component: TreasuriesComponent,
    canActivate: [authGuard],
    data: { pageName: 'Treasuries' },
  },
  {
    path: 'fetch-inventory',
    component: FetchInventoryComponent,
    canActivate: [authGuard],
    data: { pageName: 'FetchInventory' },
  },
  // bank
  {
    path: 'bank',
    component: BankIndexComponent,
    canActivate: [authGuard],
    data: { pageName: 'Bank' },
  },
  //
  {
    path: 'account-guidance',
    component: AccountGuidanceComponent,
    canActivate: [authGuard],
    data: { pageName: 'AccountGuidance' },
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class FinTreeRoutingModule {}
