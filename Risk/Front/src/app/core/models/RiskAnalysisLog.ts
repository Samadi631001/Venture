export interface RiskAnalysisLog {
  id: number;
  guid: string;
  revision: number;
  date: string | null;
  riskAnalysisId: number | null;
  riskRecordId: number | null;
  previousAnalysisDate: string | null;
  consequenceBeforeId: number | null;
  probabilityBeforeId: number | null;
  previousApproachIds: string | null;
  processStepId: number | null;
  processPeriodId: number | null;
  newAnalysisDate: string | null;
  consequenceAfterId: number | null;
  newApproachIds: string | null;
}
