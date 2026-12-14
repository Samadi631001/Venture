export interface RiskRecord {
  id: number;
  guid: string;
  revision: number;
  riskAssessmentFormId: number | null;
  date: string | null;
  processType: number | null;
  groupDescription: string | null;
  description: string | null;
  firstConsequence: string | null;
  secondConsequence: string | null;
  thirdConsequence: string | null;
  comment: string | null;
  timeRisk: number | null;
  locationType: number | null;
  identity: number | null;
  internalRiskTypeId: number | null;
  riskTypeId: number | null;
  unitGuid: string | null;
}
