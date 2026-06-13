export interface Bug {
  id: number;
  title: string;
  description: string;
  reportedBy: string;
  assignedTo?: string;
  status: string;
  statusId: number;
  createdAt: string;
  updatedAt?: string;
}

export interface CreateBug {
  title: string;
  description: string;
  reportedBy: string;
  assignedTo?: string;
  status: number;
}

export interface UpdateBug extends CreateBug {}

export interface BugSummary {
  total: number;
  open: number;
  workInProgress: number;
  hold: number;
  closed: number;
  rejected: number;
}

export enum BugStatus {
  Open = 1,
  WorkInProgress = 2,
  Hold = 3,
  Closed = 4,
  Rejected = 5
}

export const BugStatusLabels: Record<number, string> = {
  1: 'Open',
  2: 'Work In Progress',
  3: 'Hold',
  4: 'Closed',
  5: 'Rejected'
};
