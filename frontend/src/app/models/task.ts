export type TaskPriority = 'Low' | 'Medium' | 'High';
export type TaskStatus = 'Todo' | 'InProgress' | 'Done';

export interface Task {
  id: number;
  title: string;
  description: string | null;
  priority: TaskPriority;
  status: TaskStatus;
  dueDate: string | null;
  createdAt: string;
  updatedAt?: string;
  completedAt: string | null;
}

export interface TaskSearchResult {
  totalCount: number;
  tasks: Task[];
}

export interface TaskPayload {
  title: string;
  description: string | null;
  priority: TaskPriority;
  dueDate: string | null;
}