export interface ControlHeader {
  id: number;
  guid: string;
  revision: number;
  date: string | null;
  projectId: number | null;
  processStepId: number | null;
  processPeriodId: number | null;
  number: number | null;
  riskDetailId: number | null;
  riskHeaderId: number | null;
}
