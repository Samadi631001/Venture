export interface Intensity {
  id: number;
  guid: string;
  revision: number;
  intensityFactor: number | null;
  intensityTitle: string | null;
  intensityRange: string | null;
  ventureColumnId: number | null;
  ventureType: number | null;
}
