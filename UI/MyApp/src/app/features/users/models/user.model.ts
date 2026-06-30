export interface User {

  id: number;

  firstName: string;

  lastName: string;

  email: string;

  roleIds: number[];
    roles: string[];

  isActive: boolean;

  createdAt: string;
}