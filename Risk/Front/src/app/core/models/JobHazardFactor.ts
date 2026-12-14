export interface JobHazardFactor {
  id: number;
  guid: string;
  revision: number;
  title: string | null;
  jobHazardId: number | null;
  model: number | null;
  creationDate: string | null;
}
