export interface EnvironmentalActivity {
  id: number;
  guid: string;
  revision: number;
  description: string | null;
  exception: boolean | null;
  processType: number | null;
}
