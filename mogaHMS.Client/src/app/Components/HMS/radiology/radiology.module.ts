import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { RadiologyRoutingModule } from './radiology-routing.module';
import { ListComponent } from './list/list.component';
import { AddComponent } from './add/add.component';
import { ReactiveFormsModule } from '@angular/forms';
import { ToastModule } from 'primeng/toast';
import { SharedModule } from '../../../Shared/shared.module';


@NgModule({
  declarations: [
    ListComponent,
    AddComponent
  ],
  imports: [
    CommonModule,
    RadiologyRoutingModule,
    
    ReactiveFormsModule,
    ToastModule,
    SharedModule,
  ]
})
export class RadiologyModule { }
