export interface Tenant {
    id: number;
    name: string;
    domain: string;
    isActive: boolean;
    createdAt: string;
}
export interface CreateTenantRequest {
    name: string;
    domain: string;
    adminEmail: string;
    adminPassword: string;
}
export interface UpdateTenantRequest {
  name: string;
  domain: string;
  isActive: boolean;
}