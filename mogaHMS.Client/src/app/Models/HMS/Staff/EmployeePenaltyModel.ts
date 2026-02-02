import { CreatorModel } from "./CreatorModel";

export interface EmployeePenaltyModel extends CreatorModel {
  penaltyId: number;
  employeeId: number;
  employeeName: string;
  penaltyTypeId: number;
  penaltyType: string;
  penaltyDate: string;
  punishmentDate: string;
  deductionByDays: number;
  moneyAmount: number;
  totalDeduction: number;
  deductionAmount: number;
  deductionReason: string;
  isActive: boolean;
  workflowStatusId: number | null;
  workflowStatusNameEN: string;
  workflowStatusNameAR: string;
  totalCount: number | null;
}
