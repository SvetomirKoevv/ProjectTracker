import { User } from './user';

export interface Team {
  id: number;
  name: string;
  leaderId: number;
  leader?: User;
  users?: User[];
}
