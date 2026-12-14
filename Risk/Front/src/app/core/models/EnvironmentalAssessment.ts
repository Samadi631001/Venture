export interface EnvironmentalAssessment {
  id: number;
  guid: string;
  revision: number;
  date: string | null;
  year: number | null;
  processLevelId: number | null;
  processType: number;
  sendType: number | null;
  formNumber: string | null;
  unitGuid: string | null;
}
