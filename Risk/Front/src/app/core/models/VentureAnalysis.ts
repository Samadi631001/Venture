export interface VentureAnalysis {
  id: number;
  guid: string;
  revision: number;
  ventureId: number | null;
  creationDate: string | null;
  ventureProbabilityId: number | null;
  intensityId: number | null;
  compatibilityId: number | null;
  complexityId: number | null;
  urgencyId: number | null;
  durationId: number | null;
  impactId: number | null;
  venturePeriodId: number | null;
  processStepId: number | null;
  processPeriodId: number | null;
  sendType: number | null;
  impactScopeId: number | null;
  dominoEffectId: number | null;
}
