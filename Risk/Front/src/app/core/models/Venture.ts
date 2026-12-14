export interface Venture {
  id: number;
  guid: string;
  revision: number;
  internalRiskTypeId: number | null;
  formNumber: string | null;
  ventureType: number | null;
  description: string | null;
  ventureIdentity: number | null;
  creationDate: string | null;
  dateWrite: string | null;
  processStepId: number | null;
  processPeriodId: number | null;
  impactId: number | null;
  sendType: number | null;
  periodId: number | null;
  ventureResponseId: number | null;
  topReport: number | null;
  manageChangeNo: string | null;
  unitGuid: string | null;
}
