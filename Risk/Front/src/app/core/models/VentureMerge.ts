export interface VentureMerge {
  id: number;
  guid: string;
  revision: number;
  ventureId: number | null;
  relatedId: number | null;
  creationDate: string | null;
  lastProcessStepId: number | null;
}
