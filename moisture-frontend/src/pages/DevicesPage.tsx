import { useCallback, useEffect, useState } from 'react';
import { API } from '../lib/ApiService';
import {
  type CreateDeviceBody,
  type Device,
  type DeviceType,
  type DeviceStatus,
  type UpdateDeviceBody,
  DEVICE_TYPES,
  DEVICE_STATUS_OPTIONS,
} from '../lib/types';
import { useToast } from '../components/Toast';

export default function DevicesPage() {
  const { show } = useToast();
  const [devices, setDevices] = useState<Device[]>([]);
  const [total, setTotal] = useState(0);
  const [loading, setLoading] = useState(true);
  const [createOpen, setCreateOpen] = useState(false);
  const [editDevice, setEditDevice] = useState<Device | null>(null);
  const [busy, setBusy] = useState(false);

  const [formType, setFormType] = useState<DeviceType>('MoistureSensor');
  const [formStatus, setFormStatus] = useState<'ok' | 'fault' | 'offline'>(
    'ok',
  );
  const [formBattery, setFormBattery] = useState(80);
  const [formWatering, setFormWatering] = useState(false);
  const [formMoisture, setFormMoisture] = useState(50);

  const loadDevices = useCallback(async () => {
    setLoading(true);
    try {
      const res = await API.listDevices({ limit: 100 });
      setDevices(res.items);
      setTotal(res.total);
    } catch (e: unknown) {
      show(e instanceof Error ? e.message : 'Failed to load devices', 'error');
    } finally {
      setLoading(false);
    }
  }, [show]);

  useEffect(() => {
    loadDevices();
  }, [loadDevices]);

  const openCreate = () => {
    setFormType('MoistureSensor');
    setFormStatus('ok');
    setFormBattery(80);
    setFormWatering(false);
    setFormMoisture(50);
    setCreateOpen(true);
  };

  const openEdit = (d: Device) => {
    setEditDevice(d);
    setFormType(d.deviceType);
    setFormStatus(d.status);
    setFormBattery(d.battery);
    setFormWatering(d.watering);
    setFormMoisture(d.moisture);
  };

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setBusy(true);
    try {
      const body: CreateDeviceBody = {
        deviceType: formType,
        status: formStatus,
        battery: formBattery,
        watering: formWatering,
        moisture: formMoisture,
      };
      await API.createDevice(body);
      setCreateOpen(false);
      show('Device created', 'success');
      loadDevices();
    } catch (err: unknown) {
      show(
        err instanceof Error ? err.message : 'Failed to create device',
        'error',
      );
    } finally {
      setBusy(false);
    }
  };

  const handleUpdate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!editDevice) return;
    setBusy(true);
    try {
      const body: UpdateDeviceBody = {
        deviceType: formType,
        status: formStatus,
        battery: formBattery,
        watering: formWatering,
        moisture: formMoisture,
      };
      await API.updateDevice(editDevice.id, body);
      setEditDevice(null);
      show('Device updated', 'success');
      loadDevices();
    } catch (err: unknown) {
      show(
        err instanceof Error ? err.message : 'Failed to update device',
        'error',
      );
    } finally {
      setBusy(false);
    }
  };

  const handleDelete = async (id: number) => {
    if (!confirm('Delete this device? It will be unlinked from all plants.'))
      return;
    setBusy(true);
    try {
      await API.deleteDevice(id);
      show('Device deleted', 'success');
      loadDevices();
    } catch (err: unknown) {
      show(
        err instanceof Error ? err.message : 'Failed to delete device',
        'error',
      );
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="mx-auto max-w-4xl p-4">
      <div className="flex justify-between items-center mb-4">
        <h1 className="text-2xl font-bold">Devices</h1>
        <button type="button" className="btn btn-primary" onClick={openCreate}>
          Add device
        </button>
      </div>

      {loading ? (
        <div className="flex justify-center">
          <span className="loading loading-spinner loading-lg" />
        </div>
      ) : (
        <div className="overflow-x-auto">
          <table className="table table-zebra">
            <thead>
              <tr>
                <th>Id</th>
                <th>Type</th>
                <th>Status</th>
                <th>Battery</th>
                <th>Moisture</th>
                <th>Watering</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {devices.map((d) => (
                <tr key={d.id}>
                  <td>{d.id}</td>
                  <td>
                    <span className="badge badge-outline">{d.deviceType}</span>
                  </td>
                  <td>{d.status}</td>
                  <td>{d.battery}%</td>
                  <td>{d.moisture}</td>
                  <td>{d.watering ? 'ON' : 'OFF'}</td>
                  <td className="flex gap-1">
                    <button
                      type="button"
                      className="btn btn-ghost btn-xs"
                      onClick={() => openEdit(d)}
                    >
                      Edit
                    </button>
                    <button
                      type="button"
                      className="btn btn-ghost btn-xs text-error"
                      onClick={() => handleDelete(d.id)}
                      disabled={busy}
                    >
                      Delete
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
          <div className="text-sm text-gray-500 mt-2">{total} devices</div>
        </div>
      )}

      {!loading && devices.length === 0 && (
        <div className="alert alert-info mt-4">
          No devices. Create one to link to plants.
        </div>
      )}

      {/* Create modal */}
      <dialog
        className={`modal ${createOpen ? 'modal-open' : ''}`}
        onClose={() => setCreateOpen(false)}
      >
        <div className="modal-box">
          <h3 className="font-bold text-lg">Create device</h3>
          <form onSubmit={handleCreate} className="space-y-2 mt-2">
            <label className="label">
              <span className="label-text">Type</span>
            </label>
            <select
              className="select select-bordered w-full"
              value={formType}
              onChange={(e) => setFormType(e.target.value as DeviceType)}
            >
              {DEVICE_TYPES.map((t) => (
                <option key={t} value={t}>
                  {t}
                </option>
              ))}
            </select>
            <label className="label">
              <span className="label-text">Status</span>
            </label>
            <select
              className="select select-bordered w-full"
              value={formStatus}
              onChange={(e) => setFormStatus(e.target.value as DeviceStatus)}
            >
              {DEVICE_STATUS_OPTIONS.map((t) => (
                <option key={t} value={t}>
                  {t}
                </option>
              ))}
            </select>
            <label className="label">
              <span className="label-text">Battery (0–100)</span>
            </label>
            <input
              type="number"
              min={0}
              max={100}
              className="input input-bordered w-full"
              value={formBattery}
              onChange={(e) => setFormBattery(Number(e.target.value))}
            />
            <label className="label">
              <span className="label-text">Moisture (0–100)</span>
            </label>
            <input
              type="number"
              min={0}
              max={100}
              className="input input-bordered w-full"
              value={formMoisture}
              onChange={(e) => setFormMoisture(Number(e.target.value))}
            />
            <label className="label cursor-pointer">
              <span className="label-text">Watering</span>
              <input
                type="checkbox"
                className="toggle"
                checked={formWatering}
                onChange={(e) => setFormWatering(e.target.checked)}
              />
            </label>
            <div className="modal-action">
              <button
                type="button"
                className="btn"
                onClick={() => setCreateOpen(false)}
              >
                Cancel
              </button>
              <button
                type="submit"
                className={`btn btn-primary ${busy ? 'loading' : ''}`}
                disabled={busy}
              >
                Create
              </button>
            </div>
          </form>
        </div>
        <form method="dialog" className="modal-backdrop">
          <button type="button" onClick={() => setCreateOpen(false)}>
            close
          </button>
        </form>
      </dialog>

      {/* Edit modal */}
      <dialog
        className={`modal ${editDevice ? 'modal-open' : ''}`}
        onClose={() => setEditDevice(null)}
      >
        <div className="modal-box">
          <h3 className="font-bold text-lg">Edit device {editDevice?.id}</h3>
          <form onSubmit={handleUpdate} className="space-y-2 mt-2">
            <label className="label">
              <span className="label-text">Type</span>
            </label>
            <select
              className="select select-bordered w-full"
              value={formType}
              onChange={(e) => setFormType(e.target.value as DeviceType)}
            >
              {DEVICE_TYPES.map((t) => (
                <option key={t} value={t}>
                  {t}
                </option>
              ))}
            </select>
            <label className="label">
              <span className="label-text">Status</span>
            </label>
            <select
              className="select select-bordered w-full"
              value={formStatus}
              onChange={(e) => setFormStatus(e.target.value as DeviceStatus)}
            >
              {DEVICE_STATUS_OPTIONS.map((t) => (
                <option key={t} value={t}>
                  {t}
                </option>
              ))}
            </select>
            <label className="label">
              <span className="label-text">Battery (0–100)</span>
            </label>
            <input
              type="number"
              min={0}
              max={100}
              className="input input-bordered w-full"
              value={formBattery}
              onChange={(e) => setFormBattery(Number(e.target.value))}
            />
            <label className="label">
              <span className="label-text">Moisture (0–100)</span>
            </label>
            <input
              type="number"
              min={0}
              max={100}
              className="input input-bordered w-full"
              value={formMoisture}
              onChange={(e) => setFormMoisture(Number(e.target.value))}
            />
            <label className="label cursor-pointer">
              <span className="label-text">Watering</span>
              <input
                type="checkbox"
                className="toggle"
                checked={formWatering}
                onChange={(e) => setFormWatering(e.target.checked)}
              />
            </label>
            <div className="modal-action">
              <button
                type="button"
                className="btn"
                onClick={() => setEditDevice(null)}
              >
                Cancel
              </button>
              <button
                type="submit"
                className={`btn btn-primary ${busy ? 'loading' : ''}`}
                disabled={busy}
              >
                Save
              </button>
            </div>
          </form>
        </div>
        <form method="dialog" className="modal-backdrop">
          <button type="button" onClick={() => setEditDevice(null)}>
            close
          </button>
        </form>
      </dialog>
    </div>
  );
}
