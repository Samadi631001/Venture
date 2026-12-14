export interface MatrixCell {
  guid: string;
  consequenceGuid: string;
  consequence: string;
  probabilityGuid: string;
  probability: string;
  riskSeverityGuid: string;
  riskSeverity: string | null;
  abbreviation: string | null;
}
