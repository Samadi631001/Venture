export interface RiskControl {
  id: number;
  guid: string;
  revision: number;
  processType: number | null;
  comment: string | null;
  masterId: number | null;
  riskAnalysisId: number | null;
  riskRecordId: number | null;
}
