export interface RiskDetail {
  id: number;
  guid: string;
  revision: number;
  riskHeaderId: number | null;
  description: string | null;
  riskTypeId: number | null;
  consequenceId: number | null;
  probabilityId: number | null;
  externalFormId: number | null;
  amelType: number | null;
  approachIds: string | null;
}
