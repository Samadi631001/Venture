export interface EnvironmentalMeasurement {
  id: number;
  guid: string;
  revision: number;
  environmentalParameterId: number | null;
  parameterQtyFeatureEffectsId: number | null;
  environmentalAssessmentDetailId: number | null;
  amount: number | null;
  environmentalParameterGuid: string | null;
}
