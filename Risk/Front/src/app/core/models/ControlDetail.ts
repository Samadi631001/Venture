export interface ControlDetail {
  id: number;
  guid: string;
  revision: number;
  controlHeaderId: number | null;
  startDate: string | null;
  endDate: string | null;
  projectDetailId: number | null;
  description: string | null;
  resources: string | null;
  executorPositionGuid: string | null;
}
