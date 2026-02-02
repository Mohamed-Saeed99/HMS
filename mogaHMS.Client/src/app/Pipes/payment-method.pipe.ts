import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'paymentMethod',
})
export class PaymentMethodPipe implements PipeTransform {
  transform(value: number | string | null | undefined): string {
    if (value === null || value === undefined) return '—';

    switch (value) {
      case 1:
      case 'Cash':
        return 'نقدي';

      case 2:
      case 'Visa':
        return 'بطاقة';

      case 3:
      case 'Insurance':
        return 'تأمين';

      case 4:
      case 'Corporate':
        return 'شركات';

      default:
        return 'غير معروف';
    }
  }
}
