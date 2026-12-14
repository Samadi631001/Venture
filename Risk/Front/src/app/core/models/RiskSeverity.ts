export interface RiskSeverity {
  id: number;
  guid: string;
  revision: number;
  description: string | null;
  abbreviation: string | null;
  approachId: number | null;
  isFormIdentity: boolean | null;
}
