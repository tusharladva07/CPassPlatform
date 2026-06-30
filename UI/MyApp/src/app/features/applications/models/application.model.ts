import { ApplicationProvider } from "./create-application";

export interface Application {
  id: number;
  name: string;
  slug: string;
  description?: string;
  scopes: string[];
  createdAt: string;
  providers: ApplicationProvider[];
}