import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { PagingFilterModel } from '../../Models/Generics/PagingFilterModel';
import { PagedResponseModel } from '../../Models/Generics/PagedResponseModel';
import { catchError, Observable, of, tap } from 'rxjs';
@Injectable({
  providedIn: 'root',
})
export class FinancialService {
  baseUrl = environment.baseUrl;
  constructor(private http: HttpClient) { }
  getMainGroups(pagingFilter: PagingFilterModel) {
    return this.http.get<any>(
      this.baseUrl +
      'MainGroups?currentPage=' +
      pagingFilter.currentPage +
      '&pageSize=' +
      pagingFilter.pageSize +
      '&filterList=' +
      pagingFilter.filterList
    );
  }
  getMainGroupsById(id: number) {
    return this.http.get<any>(this.baseUrl + 'MainGroups/' + id);
  }
  addMainGroups(MainGroups: any) {
    return this.http.post<any>(this.baseUrl + 'MainGroups', MainGroups);
  }
  updateMainGroups(id: number, MainGroups: any) {
    return this.http.put<any>(this.baseUrl + 'MainGroups/' + id, MainGroups);
  }
  deleteMainGroups(id: number) {
    return this.http.delete<any>(this.baseUrl + 'MainGroups/' + id);
  }
  //
  getItemsGroups(pagingFilter: PagingFilterModel) {
    return this.http.get<any>(
      this.baseUrl +
      'ItemGroups?currentPage=' +
      pagingFilter.currentPage +
      '&pageSize=' +
      pagingFilter.pageSize +
      '&filterList=' +
      pagingFilter.filterList
    );
  }
  getItemsGroupsById(id: number) {
    return this.http.get<any>(this.baseUrl + 'ItemGroups/' + id);
  }
  addItemsGroups(ItemsGroups: any) {
    return this.http.post<any>(this.baseUrl + 'ItemGroups', ItemsGroups);
  }
  updateItemsGroups(id: number, ItemsGroups: any) {
    return this.http.put<any>(this.baseUrl + 'ItemGroups/' + id, ItemsGroups);
  }
  deleteItemsGroups(id: number) {
    return this.http.delete<any>(this.baseUrl + 'ItemGroups/' + id);
  }
  //
  getItems(pagingFilter: PagingFilterModel) {
    const params = new HttpParams()
      .set('PageNumber', pagingFilter.currentPage.toString())
      .set('PageSize', pagingFilter.pageSize.toString())
      .set('SearchTerm', pagingFilter.searchText || '')
      .set('FilterList', JSON.stringify(pagingFilter.filterList || []));

    console.log('Calling Items API with params:', {
      PageNumber: pagingFilter.currentPage,
      PageSize: pagingFilter.pageSize,
      SearchTerm: pagingFilter.searchText,
      FilterList: pagingFilter.filterList
    });

    return this.http.get<any>(this.baseUrl + 'Items', { params });
  }


  getItemStoreBalance(itemId: number, storeId: number) {
    const url = `${this.baseUrl}Items/GetItemStoreBalance?itemId=${itemId}&storeId=${storeId}`;
    return this.http.get<any>(url).pipe(
      catchError((err) => {
        console.error('Error fetching product orders', err);
        return of({ data: [], totalCount: 0 });
      })
    );
  }
  getItemsById(id: number) {
    return this.http.get<any>(this.baseUrl + 'Items/' + id);
  }
  addItem(item: any) {
    return this.http.post<any>(this.baseUrl + 'Items', item);
  }
  updateItem(id: number, item: any) {
    return this.http.put<any>(this.baseUrl + 'Items/' + id, item);
  }
  deleteItem(id: number) {
    return this.http.delete<any>(this.baseUrl + 'Items/' + id);
  }
  //
  getUnits(pagingFilter: PagingFilterModel) {
    return this.http.get<any>(
      this.baseUrl +
      'ItemUnits?currentPage=' +
      pagingFilter.currentPage +
      '&pageSize=' +
      pagingFilter.pageSize +
      '&filterList=' +
      pagingFilter.filterList
    );
  }
  getUnitsById(id: number) {
    return this.http.get<any>(this.baseUrl + 'ItemUnits/' + id);
  }
  addUnit(unit: any) {
    return this.http.post<any>(this.baseUrl + 'ItemUnits', unit);
  }
  updateUnit(id: number, unit: any) {
    return this.http.put<any>(this.baseUrl + 'ItemUnits/' + id, unit);
  }
  deleteUnit(id: number) {
    return this.http.delete<any>(this.baseUrl + 'ItemUnits/' + id);
  }
  //
  getAllProviders(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true
  ) {
    return this.http.get<any>(
      `${this.baseUrl}Suppliers?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`
    );
  }
  getSuppliersById(id: number) {
    return this.http.get<any>(this.baseUrl + 'Suppliers/' + id);
  }
  addSupplier(supplier: any) {
    return this.http.post<any>(this.baseUrl + 'Suppliers', supplier);
  }
  updateSupplier(id: number, supplier: any) {
    return this.http.put<any>(this.baseUrl + 'Suppliers/' + id, supplier);
  }
  deleteSupplier(id: number) {
    return this.http.delete<any>(this.baseUrl + 'Suppliers/' + id);
  }
  //
  getStores(pagingFilter: PagingFilterModel) {
    return this.http.get<PagedResponseModel<any>>(
      this.baseUrl +
      'Stores?currentPage=' +
      pagingFilter.currentPage +
      '&pageSize=' +
      pagingFilter.pageSize +
      '&filterList=' +
      pagingFilter.filterList
    );
  }
  getStoresById(id: number) {
    return this.http.get<any>(this.baseUrl + 'Stores/' + id);
  }
  addStore(store: any) {
    return this.http.post<any>(this.baseUrl + 'Stores', store);
  }
  updateStore(id: number, store: any) {
    return this.http.put<any>(this.baseUrl + 'Stores/' + id, store);
  }
  deleteStore(id: number) {
    return this.http.delete<any>(this.baseUrl + 'Stores/' + id);
  }
  //
  getStoresTypes(pagingFilter: PagingFilterModel) {
    return this.http.get<PagedResponseModel<any>>(
      this.baseUrl +
      'StoreTypes?currentPage=' +
      pagingFilter.currentPage +
      '&pageSize=' +
      pagingFilter.pageSize +
      '&filterList=' +
      pagingFilter.filterList
    );
  }
  getStoresTypesById(id: number) {
    return this.http.get<any>(this.baseUrl + 'StoreTypes/' + id);
  }
  addStoreType(storeType: any) {
    return this.http.post<any>(this.baseUrl + 'StoreTypes', storeType);
  }
  updateStoreType(id: number, storeType: any) {
    return this.http.put<any>(this.baseUrl + 'StoreTypes/' + id, storeType);
  }
  deleteStoreType(id: number) {
    return this.http.delete<any>(this.baseUrl + 'StoreTypes/' + id);
  }
  //
  getPurchaseRequests(pagingFilter: PagingFilterModel) {
    const url = `${this.baseUrl}PurchaseRequests`;
    const params = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchTerm: pagingFilter.searchText || ''
    };
    console.log('Calling API URL:', url, params);
    return this.http.get<PagedResponseModel<any>>(url, { params });
  }


  getPurchaseRequestsById(id: number) {
    return this.http.get<any>(this.baseUrl + 'PurchaseRequests/' + id);
  }
  addPurchaseRequest(purchaseRequest: any) {
    return this.http.post<any>(
      this.baseUrl + 'PurchaseRequests',
      purchaseRequest
    );
  }
  updatePurchaseRequest(id: number, purchaseRequest: any) {
    return this.http.put<any>(
      this.baseUrl + 'PurchaseRequests/' + id,
      purchaseRequest
    );
  }
  deletePurchaseRequest(id: number) {
    return this.http.delete<any>(this.baseUrl + 'PurchaseRequests/' + id);
  }
  //
  getapprovedPurchaseRequests(pagingFilter: PagingFilterModel) {
    return this.http.get<PagedResponseModel<any>>(
      this.baseUrl +
      'PurchaseRequests/approved?currentPage=' +
      pagingFilter.currentPage +
      '&pageSize=' +
      pagingFilter.pageSize +
      '&filterList=' +
      pagingFilter.filterList
    );
  }
  approvePurchaseRequest(id: number) {
    return this.http.put<any>(
      this.baseUrl + 'PurchaseRequests/' + id + '/approve',
      {}
    );
  }

  //
  getPurchaseOrders(pagingFilter: PagingFilterModel) {
    const url = `${this.baseUrl}PurchaseOrders`;
    const params = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchTerm: pagingFilter.searchText || ''
    };
    return this.http.get<PagedResponseModel<any>>(url, { params });
  }


  getPurchaseOrdersById(id: number) {
    return this.http.get<any>(this.baseUrl + 'PurchaseOrders/' + id);
  }
  addPurchaseOrder(purchaseOrder: any) {
    return this.http.post<any>(this.baseUrl + 'PurchaseOrders', purchaseOrder);
  }
  updatePurchaseOrder(id: number, purchaseOrder: any) {
    return this.http.put<any>(
      this.baseUrl + 'PurchaseOrders/' + id,
      purchaseOrder
    );
  }
  deletePurchaseOrder(id: number) {
    return this.http.delete<any>(this.baseUrl + 'PurchaseOrders/' + id);
  }
  //
  getOffers(pagingFilter: PagingFilterModel) {
    const url = `${this.baseUrl}PriceQuotations`;
    const params = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchTerm: pagingFilter.searchText || ''
    };
    return this.http.get<PagedResponseModel<any>>(url, { params });
  }


  getOffersById(id: number) {
    return this.http.get<any>(this.baseUrl + 'PriceQuotations/' + id);
  }
  getPriceQuotationById(id: number) {
    return this.http.get<PagedResponseModel<any>>(
      this.baseUrl + `PriceQuotations/get-by-purchase-request/${id}`
    );
  }
  getApprovedPriceQutations() {
    return this.http.get<PagedResponseModel<any>>(
      this.baseUrl + `PriceQuotations/approved`
    );
  }
  putPriceQutataion(id: number, price: any) {
    return this.http.put<any>(
      this.baseUrl + `PriceQuotations/submit-price-quotation/${id}`,
      price
    );
  }
  addOffer(offer: any) {
    return this.http.post<any>(this.baseUrl + 'PriceQuotations', offer);
  }
  updateOffer(id: number, offer: any) {
    return this.http.put<any>(this.baseUrl + 'PriceQuotations/' + id, offer);
  }
  deleteOffer(id: number) {
    return this.http.delete<any>(this.baseUrl + 'PriceQuotations/' + id);
  }
  submitPriceQuotation(id: number) {
    return this.http.put<any>(
      this.baseUrl + `PriceQuotations/submit-price-quotation/${id}`,
      {}
    );
  }

  //
  getAdditionNotifications(pagingFilter: PagingFilterModel) {
    const url = `${this.baseUrl}AdditionNotifications`;
    const params = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchTerm: pagingFilter.searchText || ''
    };
    console.log('Calling API URL:', url, params);
    return this.http.get<PagedResponseModel<any>>(url, { params });
  }

  getAdditionNotificationsById(id: number) {
    return this.http.get<any>(this.baseUrl + 'AdditionNotifications/' + id);
  }
  addAdditionNotification(additionNotification: any) {
    return this.http.post<any>(
      this.baseUrl + 'AdditionNotifications',
      additionNotification
    );
  }
  updateAdditionNotification(id: number, additionNotification: any) {
    return this.http.put<any>(
      this.baseUrl + 'AdditionNotifications/' + id,
      additionNotification
    );
  }
  deleteAdditionNotification(id: number) {
    return this.http.delete<any>(this.baseUrl + 'AdditionNotifications/' + id);
  }
  //
  getDebitNotification(pagingFilter: PagingFilterModel) {
    const url = `${this.baseUrl}DebitNotification`;
    const params = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchTerm: pagingFilter.searchText || ''
    };
    return this.http.get<PagedResponseModel<any>>(url, { params });
  }

  getDebitNotificationById(id: number) {
    return this.http.get<any>(this.baseUrl + 'DebitNotification/' + id);
  }
  addDebitNotification(debitNotification: any) {
    return this.http.post<any>(
      this.baseUrl + 'DebitNotification',
      debitNotification
    );
  }
  updateDebitNotification(id: number, debitNotification: any) {
    return this.http.put<any>(
      this.baseUrl + 'DebitNotification/' + id,
      debitNotification
    );
  }
  deleteDebitNotification(id: number) {
    return this.http.delete<any>(this.baseUrl + 'DebitNotification/' + id);
  }
  //
  getReceiptPermissions(pagingFilter: PagingFilterModel) {
    const url = `${this.baseUrl}ReceiptPermissions`;
    const params = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchTerm: pagingFilter.searchText || ''
    };
    return this.http.get<PagedResponseModel<any>>(url, { params });
  }


  getReceiptPermissionsById(id: number) {
    return this.http.get<any>(this.baseUrl + 'ReceiptPermissions/' + id);
  }
  addReceiptPermission(receiptPermission: any) {
    return this.http.post<any>(
      this.baseUrl + 'ReceiptPermissions',
      receiptPermission
    );
  }
  updateReceiptPermission(id: number, receiptPermission: any) {
    return this.http.put<any>(
      this.baseUrl + 'ReceiptPermissions/' + id,
      receiptPermission
    );
  }
  deleteReceiptPermission(id: number) {
    return this.http.delete<any>(this.baseUrl + 'ReceiptPermissions/' + id);
  }
  //
  getIssueRequests(pagingFilter: PagingFilterModel) {
    const url = `${this.baseUrl}DisbursementRequest`;
    const params = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchTerm: pagingFilter.searchText || ''
    };
    console.log('Calling API URL:', url, params);
    return this.http.get<PagedResponseModel<any>>(url, { params });
  }


  getApprovedIssueRequests() {
    return this.http.get<any>(this.baseUrl + 'DisbursementRequest/approved');
  }
  getIssueRequestById(id: number) {
    return this.http.get<any>(this.baseUrl + 'DisbursementRequest/' + id);
  }
  addIssueRequest(IssueRequest: any) {
    return this.http.post<any>(
      this.baseUrl + 'DisbursementRequest',
      IssueRequest
    );
  }
  updateIssueRequest(id: number, IssueRequest: any) {
    return this.http.put<any>(
      this.baseUrl + 'DisbursementRequest/' + id,
      IssueRequest
    );
  }
  deleteIssueRequest(id: number) {
    return this.http.delete<any>(this.baseUrl + 'DisbursementRequest/' + id);
  }
  //
  getMaterialIssuePermissions(pagingFilter: PagingFilterModel) {
    const url = `${this.baseUrl}MaterialIssuePermissions`;
    const params = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchTerm: pagingFilter.searchText || ''
    };
    console.log('Calling API URL:', url, params);
    return this.http.get<PagedResponseModel<any>>(url, { params });
  }


  getMaterialIssuePermissionsById(id: number) {
    return this.http.get<any>(this.baseUrl + 'MaterialIssuePermissions/' + id);
  }
  addMaterialIssuePermission(materialIssuePermission: any) {
    return this.http.post<any>(
      this.baseUrl + 'MaterialIssuePermissions',
      materialIssuePermission
    );
  }
  updateMaterialIssuePermission(id: number, materialIssuePermission: any) {
    return this.http.put<any>(
      this.baseUrl + 'MaterialIssuePermissions/' + id,
      materialIssuePermission
    );
  }
  deleteMaterialIssuePermission(id: number) {
    return this.http.delete<any>(
      this.baseUrl + 'MaterialIssuePermissions/' + id
    );
  }
  //
  getDispensePermissions(pagingFilter: PagingFilterModel) {
    const url = `${this.baseUrl}DispensePermissions`;

    const params = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchTerm: pagingFilter.searchText || ''
    };

    console.log('Calling API URL:', url, params);

    return this.http.get<PagedResponseModel<any>>(url, { params });
  }

  getDispensePermissionsById(id: number) {
    return this.http.get<any>(this.baseUrl + 'DispensePermissions/' + id);
  }
  addDispensePermission(dispensePermission: any) {
    return this.http.post<any>(
      this.baseUrl + 'DispensePermissions',
      dispensePermission
    );
  }
  updateDispensePermission(id: number, dispensePermission: any) {
    return this.http.put<any>(
      this.baseUrl + 'DispensePermissions/' + id,
      dispensePermission
    );
  }
  deleteDispensePermission(id: number) {
    return this.http.delete<any>(this.baseUrl + 'DispensePermissions/' + id);
  }
  // =================================
  getStockSheet(id: number) {
    return this.http.get<any>(
      this.baseUrl + 'StockCount/stock-sheet?storeId=' + id
    );
  }
  getStockCounts(pagingFilter: PagingFilterModel) {
    const params = new HttpParams()
      .set('currentPage', pagingFilter.currentPage.toString())
      .set('pageSize', pagingFilter.pageSize.toString())
      .set('searchTerm', pagingFilter.searchText || '')
      .set('filterList', JSON.stringify(pagingFilter.filterList || []));

    return this.http.get<PagedResponseModel<any>>(this.baseUrl + 'StockCount', {
      params,
    });
  }
  getStockCountById(id: number) {
    return this.http.get<PagedResponseModel<any>>(
      this.baseUrl + 'StockCount/' + id
    );
  }
  addCountingStock(stockCount: any) {
    return this.http.post<any>(this.baseUrl + 'StockCount/execute', stockCount);
  }
  //
  getTreasuries(pagingFilter: PagingFilterModel) {
    const params = new HttpParams()
      .set('PageNumber', pagingFilter.currentPage.toString())
      .set('PageSize', pagingFilter.pageSize.toString())
      .set('SearchTerm', pagingFilter.searchText ?? '');

    console.log('Calling Treasuries API with params:', {
      PageNumber: pagingFilter.currentPage,
      PageSize: pagingFilter.pageSize,
      SearchTerm: pagingFilter.searchText ?? ''
    });

    return this.http.get<any>(this.baseUrl + 'Treasuries', { params });
  }


  getEnabledTreasuries() {
    return this.http.get<any>(this.baseUrl + 'Treasuries/Movement/Enabled');
  }
  enableTreasury(id: number) {
    return this.http.put<any>(
      this.baseUrl + `Treasuries/movement/${id}/re-enable`,
      {}
    );
  }
  reDesaibleTreasury(id: number) {
    return this.http.put<any>(
      this.baseUrl + `Treasuries/Movement/${id}/Re-Disable`,
      {}
    );
  }
  getDisabledTreasuries() {
    return this.http.get<any>(this.baseUrl + 'Treasuries/Movement/Disabled');
  }
  disableTreasury(id: number, closeInDate: any) {
    return this.http.put<any>(
      this.baseUrl +
      `Treasuries/Movement/${id}/Disable?closeInDate=${closeInDate}`,
      {}
    );
  }
  getTreasuriesMovements() {
    return this.http.get<any>(this.baseUrl + 'Treasuries/all-movements');
  }
  getTreasuryMovementById(id: number) {
    return this.http.get<any>(this.baseUrl + 'Treasuries/movement/' + id);
  }
  getTreasuriesById(id: number) {
    return this.http.get<any>(this.baseUrl + 'Treasuries/' + id);
  }
  getTransactionsForTreasury(id: any) {
    return this.http.get<any>(this.baseUrl + 'Treasuries/transactions/' + id);
  }
  addTreasury(treasury: any) {
    return this.http.post<any>(this.baseUrl + 'Treasuries', treasury);
  }
  updateTreasury(id: number, treasury: any) {
    return this.http.put<any>(this.baseUrl + 'Treasuries/' + id, treasury);
  }
  deleteTreasury(id: number) {
    return this.http.delete<any>(this.baseUrl + 'Treasuries/' + id);
  }
  //
  getDailyRestrictions(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortBy: string = 'Id',
    sortDescending: boolean = true
  ) {
    const url = `${this.baseUrl}DailyRestrictions`;

    const params = {
      PageNumber: pageNumber.toString(),
      PageSize: pageSize.toString(),
      SearchTerm: searchTerm || '',
      SortBy: sortBy,
      SortDescending: sortDescending.toString()
    };
    return this.http
      .get<{ data: any[]; totalCount: number }>(url, { params })
      .pipe(
        catchError((err) => {
          console.error('Error fetching daily entries', err);
          return of({ data: [], totalCount: 0 });
        })
      );
  }

  getDailyRestrictionsById(id: number) {
    return this.http.get<any>(this.baseUrl + 'DailyRestrictions/' + id);
  }
  addDailyRestriction(dailyRestriction: any) {
    return this.http.post<any>(
      this.baseUrl + 'DailyRestrictions',
      dailyRestriction
    );
  }
  updateDailyRestriction(id: number, dailyRestriction: any) {
    return this.http.put<any>(
      this.baseUrl + 'DailyRestrictions/' + id,
      dailyRestriction
    );
  }
  postDailyEntry(id: number) {
    return this.http
      .post<{ isSuccess: boolean; message: string; data?: string }>(
        `${this.baseUrl}DailyRestrictions/${id}/post`,
        {}
      )
      .pipe(
        catchError((err) => {
          console.error('Error posting daily entry', err);
          return of({ isSuccess: false, message: 'فشل ترحيل القيد' });
        })
      );
  }
  deleteDailyRestriction(id: number) {
    return this.http.delete<any>(this.baseUrl + 'DailyRestrictions/' + id);
  }
  //
  getDailyRestrictionsTypes(pagingFilter: PagingFilterModel) {
    return this.http.get<PagedResponseModel<any>>(
      this.baseUrl +
      'RestrictionTypes?currentPage=' +
      pagingFilter.currentPage +
      '&pageSize=' +
      pagingFilter.pageSize +
      '&filterList=' +
      pagingFilter.filterList
    );
  }
  getDailyRestrictionsTypesById(id: number) {
    return this.http.get<any>(this.baseUrl + 'RestrictionTypes/' + id);
  }
  addDailyRestrictionTypes(dailyRestriction: any) {
    return this.http.post<any>(
      this.baseUrl + 'RestrictionTypes',
      dailyRestriction
    );
  }
  updateDailyRestrictionTypes(id: number, dailyRestriction: any) {
    return this.http.put<any>(
      this.baseUrl + 'RestrictionTypes/' + id,
      dailyRestriction
    );
  }
  deleteDailyRestrictionTypes(id: number) {
    return this.http.delete<any>(this.baseUrl + 'RestrictionTypes/' + id);
  }
  //
  getAccountingGuidance(pagingFilter: PagingFilterModel) {
    return this.http.get<PagedResponseModel<any>>(
      this.baseUrl +
      'AccountingGuidance?currentPage=' +
      pagingFilter.currentPage +
      '&pageSize=' +
      pagingFilter.pageSize +
      '&filterList=' +
      pagingFilter.filterList
    );
  }
  getAccountingGuidanceById(id: number) {
    return this.http.get<any>(this.baseUrl + 'AccountingGuidance/' + id);
  }
  addAccountingGuidance(accountingGuidance: any) {
    return this.http.post<any>(
      this.baseUrl + 'AccountingGuidance',
      accountingGuidance
    );
  }
  updateAccountingGuidance(id: number, accountingGuidance: any) {
    return this.http.put<any>(
      this.baseUrl + 'AccountingGuidance/' + id,
      accountingGuidance
    );
  }
  deleteAccountingGuidance(id: number) {
    return this.http.delete<any>(this.baseUrl + 'AccountingGuidance/' + id);
  }
  //
  getAccounts(pagingFilter: PagingFilterModel) {
    return this.http.get<PagedResponseModel<any>>(
      this.baseUrl +
      'AccountTree/GetAccountTreeData?currentPage=' +
      pagingFilter.currentPage +
      '&pageSize=' +
      pagingFilter.pageSize +
      '&filterList=' +
      pagingFilter.filterList
    );
  }
  //
  getBranches(pagingFilter: PagingFilterModel) {
    return this.http.post<PagedResponseModel<any>>(
      this.baseUrl + 'Branches',
      pagingFilter
    );
  }

  getBranchesById(id: number) {
    return this.http.get<any>(this.baseUrl + 'Branches/' + id);
  }
  addBranch(branch: any) {
    return this.http.post<any>(this.baseUrl + 'Branches', branch);
  }
  updateBranch(id: number, branch: any) {
    return this.http.put<any>(this.baseUrl + 'Branches/' + id, branch);
  }
  deleteBranch(id: number) {
    return this.http.delete<any>(this.baseUrl + 'Branches/' + id);
  }
  //
  getSupplyReceipts(pagingFilter: PagingFilterModel) {
    const url = `${this.baseUrl}SupplyReceipts`;
    const params = {
      PageNumber: pagingFilter.currentPage.toString(),
      PageSize: pagingFilter.pageSize.toString(),
      SearchTerm: pagingFilter.searchText || ''
    };
    return this.http.get<PagedResponseModel<any>>(url, { params });
  }

  getSupplyReceiptsById(id: number) {
    return this.http.get<any>(this.baseUrl + 'SupplyReceipts/' + id);
  }
  addSupplyReceipt(supplyReceipt: any) {
    return this.http.post<any>(this.baseUrl + 'SupplyReceipts', supplyReceipt);
  }
  updateSupplyReceipt(id: number, supplyReceipt: any) {
    return this.http.put<any>(
      this.baseUrl + 'SupplyReceipts/' + id,
      supplyReceipt
    );
  }
  deleteSupplyReceipt(id: number) {
    return this.http.delete<any>(this.baseUrl + 'SupplyReceipts/' + id);
  }
  //
  getFiscalYears() {
    return this.http.get<any>(this.baseUrl + 'FiscalYears');
  }
  postFiscalYear(fiscalYear: any) {
    return this.http.post<any>(this.baseUrl + 'FiscalYears', fiscalYear);
  }
  //
  getAccountsGuidances(pagingFilter: PagingFilterModel) {
    return this.http.get<PagedResponseModel<any>>(
      this.baseUrl +
      'AccountingGuidance?currentPage=' +
      pagingFilter.currentPage +
      '&pageSize=' +
      pagingFilter.pageSize +
      '&filterList=' +
      pagingFilter.filterList
    );
  }
  getAccountsGuidancesById(id: number) {
    return this.http.get<any>(this.baseUrl + 'AccountingGuidance/' + id);
  }
  postAccountGuidance(accountGuidance: any) {
    return this.http.post<any>(
      this.baseUrl + 'AccountingGuidance',
      accountGuidance
    );
  }
  updateAccountGuidance(id: number, accountGuidance: any) {
    return this.http.put<any>(
      this.baseUrl + 'AccountingGuidance/' + id,
      accountGuidance
    );
  }
  deleteAccountGuidance(id: number) {
    return this.http.delete<any>(this.baseUrl + 'AccountingGuidance/' + id);
  }

  /////////////////////////////////////////
  // ============================================== Accounts ==============================================
  getAllAccounts(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}Accounting/AccountTree`);
  }
  GetAccountTreeHierarchicalData(SearchText: string) {
    return this.http.get<any>(
      this.baseUrl +
      'Accounting/AccountTree/Hierarchical?SearchText=' +
      SearchText
    );
  }
  getAccountById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Accounting/AccountTree/${id}`);
  }
  addAccount(account: any) {
    return this.http.post<any>(
      `${this.baseUrl}Accounting/AccountTree/Add`,
      account
    );
  }
  importAccounts(file: File) {
    const formData = new FormData();
    formData.append('File', file);
    return this.http.post<any>(`${this.baseUrl}Accounting/import`, formData);
  }

  updateAccount(id: number, account: any) {
    return this.http.put<any>(
      `${this.baseUrl}Accounting/AccountTree/Update/${id}`,
      account
    );
  }
  deleteAccount(id: number) {
    return this.http.delete<any>(
      `${this.baseUrl}Accounting/AccountTree/Delete/${id}`
    );
  }
  // ============================================== Account Types ==============================================
  getAllAccountTypes(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true
  ): Observable<any> {
    const url = `${this.baseUrl}Accounting/AccountType?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;

    return this.http.get<any>(url).pipe(
      catchError((err) => {
        console.error('Error fetching AccountingGuidance', err);
        return of({ data: [], totalCount: 0 });
      })
    );
  }
  getAccountTypeById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Accounting/AccountType/${id}`);
  }
  addAccountType(accountType: any) {
    return this.http.post<any>(
      `${this.baseUrl}Accounting/AccountType/Add`,
      accountType
    );
  }
  updateAccountType(id: number, accountType: any) {
    return this.http.put<any>(
      `${this.baseUrl}Accounting/AccountType/Update/${id}`,
      accountType
    );
  }
  deleteAccountType(id: number) {
    return this.http.delete<any>(
      `${this.baseUrl}Accounting/AccountType/Delete/${id}`
    );
  }

  // ============================================== Cost Centers ==============================================
  getAllCostCenters(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}CostCenterTree`);
  }
  getCostCenterById(id: number) {
    return this.http.get<any>(`${this.baseUrl}CostCenterTree/${id}`);
  }
  GetCostCenterTreeHierarchicalData(SearchText: string) {
    return this.http.get<any>(
      this.baseUrl +
      'CostCenterTree/GetCostCenterTreeHierarchicalData?SearchText=' +
      SearchText
    );
  }
  addCostCenter(costCenter: any) {
    return this.http.post<any>(`${this.baseUrl}CostCenterTree`, costCenter);
  }
  updateCostCenter(id: number, costCenter: any) {
    return this.http.put<any>(
      `${this.baseUrl}CostCenterTree/${id}`,
      costCenter
    );
  }
  deleteCostCenter(id: number) {
    return this.http.delete<any>(`${this.baseUrl}CostCenterTree/${id}`);
  }
}
