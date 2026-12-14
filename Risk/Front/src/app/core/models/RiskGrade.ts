export interface RiskGrade {
  id: number;
  guid: string;
  revision: number;
  probabilityId: number | null;
  riskSeverityId: number | null;
  consequenceId: number | null;
}
