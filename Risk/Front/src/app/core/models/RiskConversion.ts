export interface RiskConversion {
  id: number;
  guid: string;
  revision: number;
  type: string | null;
  description: string | null;
  probability: string | null;
  consequence: string | null;
  mitigationActions: string | null;
  riskHeaderId: number | null;
  comment: string | null;
  priorMitigationActions: string | null;
}
