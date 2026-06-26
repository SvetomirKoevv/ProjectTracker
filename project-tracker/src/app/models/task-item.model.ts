import { TaskPriority } from './task-priority.enum';
import { Team } from './team';
import { User } from './user';

export interface TaskItem {
  id: number;
  projectId: number;
  title: string;
  isCompleted: boolean;
  dueDate?: string;
  priority: TaskPriority;
  assigneeIds?: number[];
  assignees?: User[];
}
