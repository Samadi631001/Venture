export interface JobHazardAnalysis {
  id: number;
  guid: string;
  revision: number;
  jobHazardId: number | null;
  ventureProbabilityId: number | null;
  intensityId: number | null;
  creationDate: string | null;
  jobHazardPeriodId: number | null;
  sendType: number | null;
}
