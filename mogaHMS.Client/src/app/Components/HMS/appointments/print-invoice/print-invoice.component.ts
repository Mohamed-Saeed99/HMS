import { Component, ElementRef, Input, ViewChild } from '@angular/core';
import jsPDF from 'jspdf';
import html2canvas from 'html2canvas';

@Component({
  selector: 'app-print-invoice',
  templateUrl: './print-invoice.component.html',
  styleUrls: ['./print-invoice.component.css'],
})
export class PrintInvoiceComponent {
  @ViewChild('printSection', { static: false }) printSectionRef!: ElementRef;
  @Input() invoiceData: any;
  @Input() appointmentsSelected: any;
  userName = sessionStorage.getItem('fullName');
  currentDate = new Date();

  downloadPDF() {
    const element = this.printSectionRef?.nativeElement;
    if (!element) return;

    html2canvas(element, {
      scale: 2,
      useCORS: true,
      allowTaint: false,
      backgroundColor: '#ffffff',
    }).then((canvas) => {
      if (!canvas || canvas.width === 0) {
        console.error('Canvas فاضي');
        return;
      }

      const imgData = canvas.toDataURL('image/png', 1.0);
      const pdf = new jsPDF('p', 'mm', 'a4');

      const pdfWidth = 210;
      const pdfHeight = (canvas.height * pdfWidth) / canvas.width;

      pdf.addImage(imgData, 'PNG', 0, 0, pdfWidth, pdfHeight);
      pdf.save('تذكرة_حجز.pdf');
    });
  }
}
