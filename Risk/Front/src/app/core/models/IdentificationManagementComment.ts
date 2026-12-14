export interface IdentificationManagementComment {
  id: number;
  guid: string;
  revision: number;
  description: string | null;
  riskIdentificationId: number | null;
}
