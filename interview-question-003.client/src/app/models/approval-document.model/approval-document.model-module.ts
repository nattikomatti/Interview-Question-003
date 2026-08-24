export const DOCUMENT_STATUS = {
  PENDING: 1,
  APPROVED: 2,
  REJECTED: 3
} as const;

export interface DocumentListItem {
  documentId: number;
  documentNo: string;
  title: string;
  reason: string | null;
  statusId: number;
  statusName: string;
  canApprove: boolean;
}

export interface ApprovalRequest {
  documentIds: number[];
  reason: string;
}

export interface ApprovalResult {
  updatedCount: number;
  message: string;
}
