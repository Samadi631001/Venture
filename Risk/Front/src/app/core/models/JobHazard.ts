export interface JobHazard {
  id: number;
  guid: string;
  revision: number;
  creationDate: string | null;
  title: string | null;
  hazardTypeId: number | null;
  formNumber: number | null;
  formDate: string | null;
  processPeriodId: number | null;
  processStepId: number | null;
  normalType: number | null;
  sendType: number | null;
  jobHazardPeriodId: number | null;
  unitGuid: string | null;
}
