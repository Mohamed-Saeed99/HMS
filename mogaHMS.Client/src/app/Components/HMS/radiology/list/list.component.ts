import { Component } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { PagingFilterModel } from '../../../../Models/Generics/PagingFilterModel';
import { MessageService } from 'primeng/api';
import { LabService } from '../../../../Services/HMS/lab.service';
import { SharedService } from '../../../../Services/shared.service';
import { RadiologyService } from '../../../../Services/HMS/radiology.service';

@Component({
  selector: 'app-list',
  templateUrl: './list.component.html',
  styleUrl: './list.component.css'
})
export class ListComponent {
TitleList = ['معمل التحاليل'];
  //
  radiologyOrders!: any;
  orderDetails!: any;
  total!: any;
  //
  pagingFilterModel: PagingFilterModel = {
    searchText: '',
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };

  isFilter = true;
  //
  userName = sessionStorage.getItem('fullName');
  get today(): string {
    const date = new Date();
    const dateStr = date.toLocaleDateString('ar-EG', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });

    const timeStr = date.toLocaleTimeString('ar-EG', {
      hour: 'numeric',
      minute: '2-digit',
      hour12: true,
    });

    return `${dateStr} - الساعة ${timeStr}`;
  }
  assignDoctorForm!: FormGroup;
  cancellationForm!: FormGroup;
  addResultsForm!: FormGroup;
  //
  doctors!: any[];
constructor(
    private radiologyService : RadiologyService,
    private sharedService: SharedService,
    private messageService: MessageService,
    private fb: FormBuilder
){}
ngOnInit(){
    this.getRadiologies();

}

getRadiologies(){
  this.radiologyService.getRadiologyOrders().subscribe({
    next:(res:any)=>{
this.radiologyOrders = res.result.data;
console.log(this.radiologyOrders);

    }
  })
}

  onPageChange(page: any) {
    this.pagingFilterModel.currentPage = page.page;
    this.getRadiologies();
  }

  openOrderDetails(id:number){}
}
