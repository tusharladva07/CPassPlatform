import { ProviderSetting } from "./provider-setting";

export interface Provider {

  id: number;

  name: string;

  type: string;

  isActive: boolean;

  settings: ProviderSetting[];

  createdAt: string;
}