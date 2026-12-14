export interface RiskIdentification {
  id: number;
  guid: string;
  revision: number;
  riskDetailId: number | null;
  riskHeaderId: number | null;
  locationType: number | null;
  comment: string | null;
  timeRisk: string | null;
  identity: string | null;
  date: string | null;
  internalRiskTypeIds: string | null;
  internalRiskApproachIds: string | null;
  internalRiskTypeId: number | null;
}
