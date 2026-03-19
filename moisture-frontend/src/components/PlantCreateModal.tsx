import { useState } from 'react';
import { API } from '../lib/ApiService';
import type { CreatePlantBody } from '../lib/types';
import { useToast } from './Toast';

type PlantCreateModalProps = {
  open: boolean;
  onCancel: () => void;
  onConfirm: () => void;
};

export function PlantCreateModal({
  open,
  onCancel,
  onConfirm,
}: PlantCreateModalProps) {
  const { show } = useToast();
  const [name, setName] = useState('');
  const [species, setSpecies] = useState('');
  const [location, setLocation] = useState('');
  const [notes, setNotes] = useState('');
  const [submitting, setSubmitting] = useState(false);

  if (!open) return null;

  async function onSubmit(e: React.FormEvent) {
    e.preventDefault();
    setSubmitting(true);
    try {
      const body: CreatePlantBody = {
        name,
        species,
        location: location || undefined,
        notes: notes || undefined,
      };
      await API.addPlant(body);
      clearForm();
      onConfirm();
      show('Plant added', 'success');
    } catch (e: unknown) {
      show(
        e instanceof Error ? e.message : 'Failed to create new plant',
        'error'
      );
    } finally {
      setSubmitting(false);
    }
  }

  const handleCancel = () => {
    clearForm();
    onCancel();
  };

  const clearForm = () => {
    setName('');
    setSpecies('');
    setLocation('');
    setNotes('');
  };

  const stopPropagation = (e: React.MouseEvent<HTMLDivElement>) => {
    e.stopPropagation();
  };

  return (
    <div className="modal modal-open" onClick={() => handleCancel()}>
      <div className="modal-box" onClick={stopPropagation}>
        <div className="card bg-base-100 shadow">
          <div className="card-body">
            <h2 className="card-title">Add plant</h2>
            <p className="text-sm opacity-70">
              You can link devices later on the plant detail page.
            </p>
            <form onSubmit={onSubmit} className="space-y-3">
              <div>
                <label className="label">
                  <span className="label-text">Name *</span>
                </label>
                <input
                  className="input input-bordered w-full"
                  required
                  value={name}
                  onChange={(e) => setName(e.target.value)}
                />
              </div>
              <div>
                <label className="label">
                  <span className="label-text">Species *</span>
                </label>
                <input
                  className="input input-bordered w-full"
                  required
                  value={species}
                  onChange={(e) => setSpecies(e.target.value)}
                />
              </div>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                <div>
                  <label className="label">
                    <span className="label-text">Location</span>
                  </label>
                  <input
                    className="input input-bordered w-full"
                    value={location}
                    onChange={(e) => setLocation(e.target.value)}
                  />
                </div>
                <div>
                  <label className="label">
                    <span className="label-text">Notes</span>
                  </label>
                  <input
                    className="input input-bordered w-full"
                    value={notes}
                    onChange={(e) => setNotes(e.target.value)}
                  />
                </div>
              </div>

              <div className="card-actions justify-end">
                <button
                  type="button"
                  className="btn btn-ghost"
                  onClick={handleCancel}
                >
                  Cancel
                </button>
                <button
                  className={`btn btn-primary ${submitting ? 'loading' : ''}`}
                  disabled={submitting}
                >
                  Add plant
                </button>
              </div>
            </form>
          </div>
        </div>
      </div>
    </div>
  );
}
