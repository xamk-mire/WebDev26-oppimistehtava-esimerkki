import { useCallback, useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { API } from '../lib/ApiService';
import type { Device, Plant } from '../lib/types';
import { useToast } from '../components/Toast';

export default function PlantDetailPage() {
  const { id } = useParams();
  const nav = useNavigate();
  const { show } = useToast();
  const [plant, setPlant] = useState<Plant | null>(null);
  const [loading, setLoading] = useState(true);
  const [editOpen, setEditOpen] = useState(false);
  const [linkOpen, setLinkOpen] = useState(false);
  const [allDevices, setAllDevices] = useState<Device[]>([]);
  const [editName, setEditName] = useState('');
  const [editSpecies, setEditSpecies] = useState('');
  const [editLocation, setEditLocation] = useState('');
  const [editNotes, setEditNotes] = useState('');
  const [busy, setBusy] = useState(false);

  const loadPlant = useCallback(async () => {
    if (!id) return;
    try {
      const p = await API.getPlant(+id);
      setPlant(p);
      setEditName(p.name);
      setEditSpecies(p.species);
      setEditLocation(p.location ?? '');
      setEditNotes(p.notes ?? '');
    } catch (e: unknown) {
      show(e instanceof Error ? e.message : 'Failed to get plant', 'error');
    } finally {
      setLoading(false);
    }
  }, [id, show]);

  useEffect(() => {
    loadPlant();
  }, [loadPlant]);

  const handleToggleWater = async (deviceId?: number) => {
    if (!plant) return;
    setBusy(true);
    try {
      const updated = await API.togglePlantWatering(plant.id, deviceId);
      setPlant(updated);
      show('Watering updated', 'success');
    } catch (e: unknown) {
      show(
        e instanceof Error ? e.message : 'Failed to toggle watering',
        'error',
      );
    } finally {
      setBusy(false);
    }
  };

  const handleSaveEdit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!plant) return;
    setBusy(true);
    try {
      const updated = await API.updatePlant(plant.id, {
        name: editName,
        species: editSpecies,
        location: editLocation || undefined,
        notes: editNotes || undefined,
      });
      setPlant(updated);
      setEditOpen(false);
      show('Plant updated', 'success');
    } catch (err: unknown) {
      show(
        err instanceof Error ? err.message : 'Failed to update plant',
        'error',
      );
    } finally {
      setBusy(false);
    }
  };

  const handleLinkDevice = async (deviceId: number) => {
    if (!plant) return;
    setBusy(true);
    try {
      await API.linkDeviceToPlant(plant.id, deviceId);
      const updated = await API.getPlant(plant.id);
      setPlant(updated);
      setLinkOpen(false);
      show('Device linked', 'success');
    } catch (err: unknown) {
      show(
        err instanceof Error ? err.message : 'Failed to link device',
        'error',
      );
    } finally {
      setBusy(false);
    }
  };

  const handleUnlinkDevice = async (deviceId: number) => {
    if (!plant) return;
    setBusy(true);
    try {
      await API.unlinkDeviceFromPlant(plant.id, deviceId);
      const updated = await API.getPlant(plant.id);
      setPlant(updated);
      show('Device unlinked', 'success');
    } catch (err: unknown) {
      show(
        err instanceof Error ? err.message : 'Failed to unlink device',
        'error',
      );
    } finally {
      setBusy(false);
    }
  };

  const openLinkModal = async () => {
    setLinkOpen(true);
    try {
      const res = await API.listDevices({ limit: 200 });
      const linkedIds = new Set((plant?.devices ?? []).map((d) => d.id));
      setAllDevices(res.items.filter((d) => !linkedIds.has(d.id)));
    } catch {
      setAllDevices([]);
    }
  };

  if (loading) return <div className="p-4">Loading...</div>;
  if (!plant)
    return <div className="alert alert-error m-4">Plant not found</div>;

  const devices = plant.devices ?? [];
  const wateringDevices = devices.filter((d) => d.deviceType === 'Watering');

  return (
    <div className="mx-auto max-w-3xl p-4">
      <div className="card glass shadow">
        <div className="card-body">
          <div className="flex justify-between items-start">
            <div>
              <h2 className="card-title">{plant.name}</h2>
              <p className="opacity-70">
                {plant.species}
                {plant.location ? ` • ${plant.location}` : ''}
              </p>
            </div>
            <button
              type="button"
              className="btn btn-ghost btn-sm"
              onClick={() => setEditOpen(true)}
            >
              Edit
            </button>
          </div>

          <div className="divider">Devices</div>
          {devices.length === 0 ? (
            <div className="alert alert-info">
              <span>No devices linked. Link a device below.</span>
            </div>
          ) : (
            <ul className="space-y-2">
              {devices.map((d) => (
                <li
                  key={d.id}
                  className="flex flex-wrap items-center justify-between gap-2 p-2 bg-base-200 rounded-lg"
                >
                  <div className="flex flex-wrap gap-2 items-center">
                    <span className="badge badge-outline">{d.deviceType}</span>
                    <span className="badge badge-ghost">
                      Moist {d.moisture}
                    </span>
                    <span className="badge badge-ghost">Batt {d.battery}</span>
                    {d.deviceType === 'Watering' && (
                      <label className="flex items-center gap-1">
                        <input
                          type="checkbox"
                          className="toggle toggle-sm"
                          checked={d.watering}
                          onChange={() => handleToggleWater(d.id)}
                          disabled={busy}
                        />
                        <span className="text-xs">
                          {d.watering ? 'ON' : 'OFF'}
                        </span>
                      </label>
                    )}
                  </div>
                  <button
                    type="button"
                    className="btn btn-ghost btn-xs text-error"
                    onClick={() => handleUnlinkDevice(d.id)}
                    disabled={busy}
                  >
                    Unlink
                  </button>
                </li>
              ))}
            </ul>
          )}

          {wateringDevices.length > 0 && (
            <div className="mt-2">
              <button
                type="button"
                className="btn btn-primary btn-sm"
                onClick={() => handleToggleWater()}
                disabled={busy}
              >
                Toggle all watering
              </button>
            </div>
          )}

          <div className="mt-4">
            <button
              type="button"
              className="btn btn-outline btn-sm"
              onClick={openLinkModal}
              disabled={busy}
            >
              Link device
            </button>
          </div>

          <div className="card-actions justify-between mt-4">
            <button className="btn" onClick={() => nav(-1)}>
              Return
            </button>
          </div>
        </div>
      </div>

      {/* Edit plant modal */}
      <dialog
        className={`modal ${editOpen ? 'modal-open' : ''}`}
        onClose={() => setEditOpen(false)}
      >
        <div className="modal-box">
          <h3 className="font-bold text-lg">Edit plant</h3>
          <form onSubmit={handleSaveEdit} className="space-y-2 mt-2">
            <input
              className="input input-bordered w-full"
              placeholder="Name"
              value={editName}
              onChange={(e) => setEditName(e.target.value)}
              required
            />
            <input
              className="input input-bordered w-full"
              placeholder="Species"
              value={editSpecies}
              onChange={(e) => setEditSpecies(e.target.value)}
              required
            />
            <input
              className="input input-bordered w-full"
              placeholder="Location"
              value={editLocation}
              onChange={(e) => setEditLocation(e.target.value)}
            />
            <input
              className="input input-bordered w-full"
              placeholder="Notes"
              value={editNotes}
              onChange={(e) => setEditNotes(e.target.value)}
            />
            <div className="modal-action">
              <button
                type="button"
                className="btn"
                onClick={() => setEditOpen(false)}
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
          <button type="button" onClick={() => setEditOpen(false)}>
            close
          </button>
        </form>
      </dialog>

      {/* Link device modal */}
      <dialog
        className={`modal ${linkOpen ? 'modal-open' : ''}`}
        onClose={() => setLinkOpen(false)}
      >
        <div className="modal-box">
          <h3 className="font-bold text-lg">Link device</h3>
          {allDevices.length === 0 ? (
            <p className="py-2">
              No devices available to link, or all are already linked. Create
              devices from the Devices page.
            </p>
          ) : (
            <ul className="menu py-2">
              {allDevices.map((d) => (
                <li key={d.id}>
                  <button
                    type="button"
                    onClick={() => handleLinkDevice(d.id)}
                    disabled={busy}
                  >
                    {d.deviceType} (id {d.id}) – Batt {d.battery}%
                  </button>
                </li>
              ))}
            </ul>
          )}
          <div className="modal-action">
            <button
              type="button"
              className="btn"
              onClick={() => setLinkOpen(false)}
            >
              Close
            </button>
          </div>
        </div>
        <form method="dialog" className="modal-backdrop">
          <button type="button" onClick={() => setLinkOpen(false)}>
            close
          </button>
        </form>
      </dialog>
    </div>
  );
}
