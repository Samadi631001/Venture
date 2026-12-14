export interface VenturePeriod {
  id: number;
  guid: string;
  revision: number;
  startDate: string | null;
  endDate: string | null;
  closePeriod: boolean | null;
  periodDescription: string | null;
  isVisible: boolean | null;
  relatedId: number | null;
}
