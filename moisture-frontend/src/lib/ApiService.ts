import { parsePlantListQuery } from './PlantListQuery';
import type {
  AuthResponse,
  CreateDeviceBody,
  CreatePlantBody,
  Device,
  DevicesListResponse,
  DeviceStatus,
  DeviceType,
  ListResponse,
  Plant,
  PlantListQuery,
  UpdateDeviceBody,
  UpdatePlantBody,
} from './types';

const API_BASE = import.meta.env.VITE_API_BASE ?? 'http://localhost:8001/api';
let TOKEN: string | null = null;

export function setApiToken(t: string | null) {
  TOKEN = t;
}

function buildHeaders(extra?: Record<string, string>): Headers {
  const h = new Headers({ 'Content-Type': 'application/json' });
  if (TOKEN) h.set('Authorization', `Bearer ${TOKEN}`);
  if (extra) for (const [k, v] of Object.entries(extra)) h.set(k, v);
  return h;
}

export const API = {
  listPlants,
  getPlant,
  addPlant,
  updatePlant,
  togglePlantWatering,
  deletePlant,
  getPlantDevices,
  linkDeviceToPlant,
  unlinkDeviceFromPlant,
  listDevices,
  getDevice,
  createDevice,
  updateDevice,
  deleteDevice,
  login,
  register,
};

// --- Plants ---
export async function listPlants(query: PlantListQuery): Promise<ListResponse> {
  const qs = parsePlantListQuery(query);
  const res = await fetch(`${API_BASE}/plants${qs ? `?${qs}` : ''}`, {
    method: 'GET',
    headers: buildHeaders(),
  });
  if (!res.ok) throw new Error(`GET /plants -> ${res.status}`);
  return res.json();
}

export async function getPlant(id: number): Promise<Plant> {
  const res = await fetch(`${API_BASE}/plants/${id}`, {
    method: 'GET',
    headers: buildHeaders(),
  });
  if (!res.ok) throw new Error(`GET /plants/${id} -> ${res.status}`);
  return res.json();
}

export async function addPlant(input: CreatePlantBody): Promise<Plant> {
  const res = await fetch(`${API_BASE}/plants`, {
    method: 'POST',
    headers: buildHeaders(),
    body: JSON.stringify(input),
  });
  if (!res.ok) throw new Error(`POST /plants -> ${res.status}`);
  return res.json();
}

export async function updatePlant(
  id: number,
  input: UpdatePlantBody,
): Promise<Plant> {
  const res = await fetch(`${API_BASE}/plants/${id}`, {
    method: 'PUT',
    headers: buildHeaders(),
    body: JSON.stringify(input),
  });
  if (!res.ok) throw new Error(`PUT /plants/${id} -> ${res.status}`);
  return res.json();
}

export async function togglePlantWatering(
  plantId: number,
  deviceId?: number,
): Promise<Plant> {
  const url =
    deviceId != null
      ? `${API_BASE}/plants/${plantId}/water?deviceId=${deviceId}`
      : `${API_BASE}/plants/${plantId}/water`;
  const res = await fetch(url, { method: 'POST', headers: buildHeaders() });
  if (!res.ok)
    throw new Error(`POST /plants/${plantId}/water -> ${res.status}`);
  return res.json();
}

export async function deletePlant(id: number): Promise<void> {
  const res = await fetch(`${API_BASE}/plants/${id}`, {
    method: 'DELETE',
    headers: buildHeaders(),
  });
  if (!res.ok) throw new Error(`DELETE /plants/${id} -> ${res.status}`);
}

export async function getPlantDevices(plantId: number): Promise<Device[]> {
  const res = await fetch(`${API_BASE}/plants/${plantId}/devices`, {
    method: 'GET',
    headers: buildHeaders(),
  });
  if (!res.ok)
    throw new Error(`GET /plants/${plantId}/devices -> ${res.status}`);
  return res.json();
}

export async function linkDeviceToPlant(
  plantId: number,
  deviceId: number,
): Promise<void> {
  const res = await fetch(`${API_BASE}/plants/${plantId}/devices/${deviceId}`, {
    method: 'POST',
    headers: buildHeaders(),
  });
  if (!res.ok)
    throw new Error(
      `POST /plants/${plantId}/devices/${deviceId} -> ${res.status}`,
    );
}

export async function unlinkDeviceFromPlant(
  plantId: number,
  deviceId: number,
): Promise<void> {
  const res = await fetch(`${API_BASE}/plants/${plantId}/devices/${deviceId}`, {
    method: 'DELETE',
    headers: buildHeaders(),
  });
  if (!res.ok)
    throw new Error(
      `DELETE /plants/${plantId}/devices/${deviceId} -> ${res.status}`,
    );
}

// --- Devices ---
export async function listDevices(params?: {
  status?: DeviceStatus;
  deviceType?: DeviceType;
  offset?: number;
  limit?: number;
}): Promise<DevicesListResponse> {
  const sp = new URLSearchParams();
  if (params?.status) sp.set('status', params.status);
  if (params?.deviceType) sp.set('deviceType', params.deviceType);
  if (params?.offset != null) sp.set('offset', String(params.offset));
  if (params?.limit != null) sp.set('limit', String(params.limit));
  const qs = sp.toString();
  const res = await fetch(`${API_BASE}/devices${qs ? `?${qs}` : ''}`, {
    method: 'GET',
    headers: buildHeaders(),
  });
  if (!res.ok) throw new Error(`GET /devices -> ${res.status}`);
  return res.json();
}

export async function getDevice(id: number): Promise<Device> {
  const res = await fetch(`${API_BASE}/devices/${id}`, {
    method: 'GET',
    headers: buildHeaders(),
  });
  if (!res.ok) throw new Error(`GET /devices/${id} -> ${res.status}`);
  return res.json();
}

export async function createDevice(input: CreateDeviceBody): Promise<Device> {
  const res = await fetch(`${API_BASE}/devices`, {
    method: 'POST',
    headers: buildHeaders(),
    body: JSON.stringify(input),
  });
  if (!res.ok) throw new Error(`POST /devices -> ${res.status}`);
  return res.json();
}

export async function updateDevice(
  id: number,
  input: UpdateDeviceBody,
): Promise<Device> {
  const res = await fetch(`${API_BASE}/devices/${id}`, {
    method: 'PUT',
    headers: buildHeaders(),
    body: JSON.stringify(input),
  });
  if (!res.ok) throw new Error(`PUT /devices/${id} -> ${res.status}`);
  return res.json();
}

export async function deleteDevice(id: number): Promise<void> {
  const res = await fetch(`${API_BASE}/devices/${id}`, {
    method: 'DELETE',
    headers: buildHeaders(),
  });
  if (!res.ok) throw new Error(`DELETE /devices/${id} -> ${res.status}`);
}

// --- Auth ---
export async function login(
  email: string,
  password: string,
): Promise<AuthResponse> {
  const res = await fetch(`${API_BASE}/auth/login`, {
    method: 'POST',
    headers: buildHeaders(),
    body: JSON.stringify({ email, password }),
  });
  if (!res.ok) {
    const msg = await safeErrorMessage(res);
    throw new Error(`Login failed: ${msg}`);
  }
  const data = (await res.json()) as AuthResponse;
  setApiToken(data.token);
  return data;
}

export async function register(
  email: string,
  password: string,
  name?: string,
): Promise<AuthResponse> {
  const res = await fetch(`${API_BASE}/auth/register`, {
    method: 'POST',
    headers: buildHeaders(),
    body: JSON.stringify({ email, password, name }),
  });
  if (!res.ok) {
    const msg = await safeErrorMessage(res);
    throw new Error(`Register failed: ${msg}`);
  }
  const data = (await res.json()) as AuthResponse;
  setApiToken(data.token);
  return data;
}

async function safeErrorMessage(res: Response): Promise<string> {
  try {
    const json = await res.json();
    if (json?.error) return json.error;
    return `HTTP ${res.status}`;
  } catch {
    return `HTTP ${res.status}`;
  }
}
