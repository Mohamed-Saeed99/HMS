import { Injectable } from '@angular/core';
import html2pdf from 'html2pdf.js';

@Injectable({
  providedIn: 'root',
})
export class PdfService {
  constructor() {}
  downloadActiveReport() {
    const activeModal = document.querySelector('.modal.show');
    if (!activeModal) {
      console.warn('No Open Modal Found');
      return;
    }

    const printSection = activeModal.querySelector(
      '[id^="print"]'
    ) as HTMLElement | null;
    if (!printSection) {
      console.warn('No Print Section Found');
      return;
    }

    const titleElement = activeModal.querySelector('.modal-title');
    const reportTitle =
      titleElement?.textContent?.trim().replace(/\s+/g, '_') || 'Report_ERP';

    document.body.classList.add('print-mode');

    const headerDiv = document.createElement('div');
    headerDiv.style.display = 'flex';
    headerDiv.style.justifyContent = 'space-between';
    headerDiv.style.alignItems = 'center';
    headerDiv.style.marginBottom = '20px';

    const logoImg = document.createElement('img');
    logoImg.src = '/assets/vendors/imgs/logo.png';
    logoImg.style.height = '50px';
    logoImg.style.objectFit = 'contain';

    const titleSpan = document.createElement('span');
    titleSpan.textContent = reportTitle;
    titleSpan.style.fontSize = '18px';
    titleSpan.style.fontWeight = 'bold';

    headerDiv.appendChild(titleSpan);
    headerDiv.appendChild(logoImg);

    printSection.prepend(headerDiv);

    setTimeout(() => {
      const opt = {
        margin: [10, 10, 10, 10] as [number, number, number, number],
        filename: `${reportTitle}.pdf`,
        image: { type: 'jpeg' as const, quality: 0.98 },
        html2canvas: { scale: 2, useCORS: true },
        jsPDF: { unit: 'mm', format: 'a4', orientation: 'landscape' as const },
        pagebreak: { mode: ['avoid-all', 'css', 'legacy'] as const },
      };

      html2pdf()
        .set(opt)
        .from(printSection)
        .save()
        .then(() => {
          document.body.classList.remove('print-mode');
          printSection.removeChild(headerDiv);
        })
        .catch(() => {
          document.body.classList.remove('print-mode');
          printSection.removeChild(headerDiv);
        });
    }, 300);
  }
}
