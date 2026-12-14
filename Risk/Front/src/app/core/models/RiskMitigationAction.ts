export interface RiskMitigationAction {
  id: number;
  guid: string;
  revision: number;
  description: string | null;
  riskDetailId: number | null;
  state: number | null;
}
