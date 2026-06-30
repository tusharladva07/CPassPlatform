import { ProviderSetting } from "./provider-setting";

export interface CreateProviderRequest {

  name: string;

  type: string;

  settings: ProviderSetting[];
}