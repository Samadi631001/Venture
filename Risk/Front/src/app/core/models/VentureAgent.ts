export interface VentureAgent {
  id: number;
  guid: string;
  revision: number;
  description: string | null;
  ventureId: number | null;
  agentRiskTypeInsideId: number | null;
}
