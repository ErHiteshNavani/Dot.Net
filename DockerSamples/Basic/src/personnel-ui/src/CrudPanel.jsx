import { useState } from 'react';

const emptyForm = (fields) => Object.fromEntries(fields.map((f) => [f.name, '']));

/** A table with an add/edit form, driven by the column and field definitions. */
export default function CrudPanel({ title, api, rows, columns, fields, onChanged }) {
  const [form, setForm] = useState(() => emptyForm(fields));
  const [editingId, setEditingId] = useState(null);
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);

  const reset = () => {
    setForm(emptyForm(fields));
    setEditingId(null);
  };

  async function run(action) {
    setBusy(true);
    setError('');
    try {
      await action();
      await onChanged();
    } catch (e) {
      setError(e.message);
    } finally {
      setBusy(false);
    }
  }

  function submit(event) {
    event.preventDefault();
    const data = Object.fromEntries(
      fields.map((f) => [f.name, f.numeric ? Number(form[f.name]) : form[f.name]]),
    );
    run(async () => {
      if (editingId === null) await api.create(data);
      else await api.update(editingId, data);
      reset();
    });
  }

  function edit(row) {
    setError('');
    setEditingId(row.id);
    setForm(Object.fromEntries(fields.map((f) => [f.name, String(row[f.name] ?? '')])));
  }

  function remove(row) {
    if (!window.confirm(`Delete this ${title.toLowerCase()}?`)) return;
    run(async () => {
      await api.remove(row.id);
      if (row.id === editingId) reset();
    });
  }

  return (
    <section>
      <h2>{title}</h2>
      {error && <p className="error" role="alert">{error}</p>}

      <form onSubmit={submit}>
        {fields.map((f) => {
          const props = {
            value: form[f.name],
            required: true,
            onChange: (e) => setForm({ ...form, [f.name]: e.target.value }),
          };
          return (
            <label key={f.name}>
              {f.label}
              {f.options ? (
                <select {...props}>
                  <option value="">Select…</option>
                  {f.options.map((o) => (
                    <option key={o.value} value={o.value}>{o.label}</option>
                  ))}
                </select>
              ) : (
                <input {...props} type={f.type ?? 'text'} min={f.min} step={f.step} maxLength={f.maxLength} />
              )}
            </label>
          );
        })}
        <div className="actions">
          <button type="submit" disabled={busy}>{editingId === null ? 'Add' : 'Save'}</button>
          {editingId !== null && <button type="button" onClick={reset}>Cancel</button>}
        </div>
      </form>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              {columns.map((c) => <th key={c.label}>{c.label}</th>)}
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {rows.map((row) => (
              <tr key={row.id}>
                {columns.map((c) => <td key={c.label}>{c.value(row)}</td>)}
                <td className="actions">
                  <button type="button" onClick={() => edit(row)} disabled={busy}>Edit</button>
                  <button type="button" onClick={() => remove(row)} disabled={busy}>Delete</button>
                </td>
              </tr>
            ))}
            {rows.length === 0 && (
              <tr><td colSpan={columns.length + 1}>No records yet.</td></tr>
            )}
          </tbody>
        </table>
      </div>
    </section>
  );
}
