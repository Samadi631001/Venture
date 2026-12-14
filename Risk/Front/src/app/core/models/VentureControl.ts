export interface VentureControl {
  id: number;
  guid: string;
  revision: number;
  jobHazardId: number | null;
  environmentalAssessmentDetailId: number | null;
  ventureId: number | null;
  description: string | null;
  comment: string | null;
  ventureControlStatusId: number | null;
  number: string | null;
  controlStatusDescription: string | null;
  creationDate: string | null;
  ventureControlTypeId: number | null;
  ventureRelationList: string | null;
  duplicatedId: number | null;
  actionDate: string | null;
  formDefinitionId: number | null;
  leadUnitGuid: string | null;
}
