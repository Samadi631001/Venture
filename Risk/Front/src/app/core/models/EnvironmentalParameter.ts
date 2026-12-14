export interface EnvironmentalParameter {
  id: number;
  guid: string;
  revision: number;
  parent: number | null;
  levelNo: number | null;
  code: number | null;
  isLastLevel: boolean | null;
  title: string | null;
  score: number | null;
  totalCode: string | null;
  pollutantTitle: string | null;
  measuringUnit: string | null;
  acceptableLimit: string | null;
}
