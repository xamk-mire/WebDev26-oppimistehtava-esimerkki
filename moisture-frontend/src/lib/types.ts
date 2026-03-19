/** DeviceStatus for plant list query (string); API uses numeric 0=Ok, 1=Fault, 2=Offline */
export type DeviceStatus = 'ok' | 'fault' | 'offline';

/** DeviceType in API is numeric: 0=Watering, 1=Light, 2=MoistureSensor, 3=TemperatureSensor, 4=HumiditySensor, 5=LightSensor */
export type DeviceType =
  | 'Watering'
  | 'Light'
  | 'MoistureSensor'
  | 'TemperatureSensor'
  | 'HumiditySensor'
  | 'LightSensor';

export const DEVICE_TYPES: DeviceType[] = [
  'Watering',
  'Light',
  'MoistureSensor',
  'TemperatureSensor',
  'HumiditySensor',
  'LightSensor',
];

export const DEVICE_STATUS_OPTIONS: DeviceStatus[] = ['ok', 'fault', 'offline'];

export type Device = {
  id: number;
  deviceType: DeviceType;
  status: DeviceStatus;
  battery: number;
  watering: boolean;
  moisture: number;
};

export type Plant = {
  id: number;
  name: string;
  species: string;
  location?: string | null;
  notes?: string | null;
  devices: Device[];
};

export type CreatePlantBody = {
  name: string;
  species: string;
  location?: string | null;
  notes?: string | null;
  deviceIds?: number[];
};

export type UpdatePlantBody = {
  name?: string;
  species?: string;
  location?: string | null;
  notes?: string | null;
};

export type ListResponse = {
  total: number;
  offset: number;
  limit: number;
  items: Plant[];
};

export type DevicesListResponse = {
  total: number;
  offset: number;
  limit: number;
  items: Device[];
};

export type CreateDeviceBody = {
  deviceType: DeviceType;
  status: DeviceStatus;
  battery: number;
  watering: boolean;
  moisture: number;
};

export type UpdateDeviceBody = {
  deviceType?: DeviceType;
  status?: DeviceStatus;
  battery?: number;
  watering?: boolean;
  moisture?: number;
};

export type AuthUser = {
  id: number;
  email: string;
  name?: string | null;
};

export type AuthResponse = {
  token: string;
  user: AuthUser;
};

export type PlantListSortField =
  | 'name'
  | 'species'
  | 'createdAt'
  | 'updatedAt'
  | 'moisture'
  | 'battery';

export type PlantListQuery = {
  q?: string;
  status?: DeviceStatus;
  watering?: boolean;
  species?: string;
  sort: PlantListSortField;
  order: 'asc' | 'desc';
  offset: number;
  limit: number;
};
