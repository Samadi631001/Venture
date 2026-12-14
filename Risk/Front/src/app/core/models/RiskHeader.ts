export interface RiskHeader {
  id: number;
  guid: string;
  revision: number;
  date: string | null;
  number: number | null;
  processStepId: number | null;
  processPeriodId: number | null;
  riskAssessmentFormId: number | null;
  externalFormHeaderId: number | null;
  unitGuid: string | null;
}
