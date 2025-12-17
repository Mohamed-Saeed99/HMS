import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { LabRoutingModule } from './lab-routing.module';
import { AddComponent } from './add/add.component';
import { ListComponent } from './list/list.component';
import { ReactiveFormsModule } from '@angular/forms';
import { ToastModule } from 'primeng/toast';
import { SharedModule } from '../../../Shared/shared.module';

@NgModule({
  declarations: [AddComponent, ListComponent],
  imports: [
    CommonModule,
    LabRoutingModule,
    ReactiveFormsModule,
    ToastModule,
    SharedModule,
  ],
})
export class LabModule {}
