export interface Workflow {
  id: number;
  guid: string;
  revision: number;
  formDefinitionId: number | null;
  masterId: number | null;
  detailId: number | null;
  processStepId: number | null;
  date: string | null;
  time: string | null;
  comment: string | null;
  isRead: boolean | null;
  sendType: number | null;
  receivedDate: string | null;
  receivedTime: string | null;
  senderPositionGuid: string;
  receiverPositionGuid: string;
}
