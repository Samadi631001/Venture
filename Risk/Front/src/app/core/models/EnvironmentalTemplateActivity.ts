export interface EnvironmentalTemplateActivity {
  id: number;
  guid: string;
  revision: number;
  environmentalActivityId: number | null;
  environmentalTemplateUnitId: number | null;
  unitGuid: string | null;
}
