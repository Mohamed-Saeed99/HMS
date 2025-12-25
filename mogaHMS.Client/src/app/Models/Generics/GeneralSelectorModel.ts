export class GeneralSelectorModel {
  [x: string]: any;
  value: any;
  name: any;
  code?: any;
  isSelected?: boolean = false;
  color?: string | null;
  bgColor?: string | null;
  branchId?: number | null;
  branchName?: string | null;
  vacationDays?: number | null;
}
