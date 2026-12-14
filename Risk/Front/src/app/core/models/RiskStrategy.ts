export interface RiskStrategy {
  id: number;
  guid: string;
  revision: number;
  latinName: string | null;
  title: string | null;
  qspmScore: number | null;
}
