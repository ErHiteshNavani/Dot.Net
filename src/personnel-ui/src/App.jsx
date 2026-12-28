import { useCallback, useEffect, useState } from 'react';
import { employees, persons } from './api.js';
import CrudPanel from './CrudPanel.jsx';

export default function App() {
  const [data, setData] = useState({ persons: [], employees: [] });
  const [error, setError] = useState('');

  // Employee rows show person names, so both lists are reloaded after any change.
  const load = useCallback(async () => {
    try {
      const [p, e] = await Promise.all([persons.list(), employees.list()]);
      setData({ persons: p, employees: e });
      setError('');
    } catch (err) {
      setError(err.message);
    }
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  const personOptions = data.persons.map((p) => ({ value: p.id, label: `${p.firstName} ${p.lastName}` }));

  return (
    <main>
      <h1>Personnel</h1>
      {error && (
        <p className="error" role="alert">
          {error} <button type="button" onClick={load}>Retry</button>
        </p>
      )}

      <CrudPanel
        title="Person"
        api={persons}
        rows={data.persons}
        onChanged={load}
        columns={[
          { label: 'Name', value: (p) => `${p.firstName} ${p.lastName}` },
          { label: 'Email', value: (p) => p.email },
          { label: 'Date of birth', value: (p) => p.dateOfBirth },
        ]}
        fields={[
          { name: 'firstName', label: 'First name', maxLength: 100 },
          { name: 'lastName', label: 'Last name', maxLength: 100 },
          { name: 'email', label: 'Email', type: 'email', maxLength: 200 },
          { name: 'dateOfBirth', label: 'Date of birth', type: 'date' },
        ]}
      />

      <CrudPanel
        title="Employee"
        api={employees}
        rows={data.employees}
        onChanged={load}
        columns={[
          { label: 'Number', value: (e) => e.employeeNumber },
          { label: 'Name', value: (e) => `${e.firstName} ${e.lastName}` },
          { label: 'Department', value: (e) => e.department },
          { label: 'Job title', value: (e) => e.jobTitle },
          { label: 'Hired', value: (e) => e.hireDate },
          { label: 'Salary', value: (e) => e.salary.toLocaleString() },
        ]}
        fields={[
          { name: 'personId', label: 'Person', options: personOptions, numeric: true },
          { name: 'employeeNumber', label: 'Employee number', maxLength: 20 },
          { name: 'department', label: 'Department', maxLength: 100 },
          { name: 'jobTitle', label: 'Job title', maxLength: 100 },
          { name: 'hireDate', label: 'Hire date', type: 'date' },
          { name: 'salary', label: 'Salary', type: 'number', min: 0, step: '0.01', numeric: true },
        ]}
      />
    </main>
  );
}
