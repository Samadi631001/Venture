export interface RiskAnalysis {
  id: number;
  guid: string;
  revision: number;
  date: string | null;
  number: string | null;
  riskRecordId: number | null;
  consequenceId: number | null;
  probabilityId: number | null;
  approachIds: string | null;
  processStepId: number | null;
  processPeriodId: number | null;
}
