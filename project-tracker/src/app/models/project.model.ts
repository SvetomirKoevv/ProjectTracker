import { TaskItem } from './task-item.model';
import { Team } from './team';

export interface Project {
  id: number;
  name: string;
  description: string;
  createdAtDate: string;
  teamId: number;
  team: Team;
  tasks?: TaskItem[];
}
