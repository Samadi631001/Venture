export interface ProcessStep {
  id: number;
  guid: string;
  revision: number;
  firstDescription: string | null;
  secondDescription: string | null;
}
