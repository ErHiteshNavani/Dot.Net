async function request(method, path, body) {
  const response = await fetch(`/api/${path}`, {
    method,
    headers: body ? { 'Content-Type': 'application/json' } : undefined,
    body: body ? JSON.stringify(body) : undefined,
  });

  if (!response.ok) {
    // The API reports failures as ProblemDetails; validation errors are under "errors".
    const problem = await response.json().catch(() => null);
    const errors = problem?.errors ? Object.values(problem.errors).flat().join(' ') : '';
    throw new Error(errors || problem?.detail || problem?.title || `Request failed (${response.status})`);
  }

  return response.status === 204 ? null : response.json();
}

const resource = (name) => ({
  list: () => request('GET', name),
  create: (data) => request('POST', name, data),
  update: (id, data) => request('PUT', `${name}/${id}`, data),
  remove: (id) => request('DELETE', `${name}/${id}`),
});

export const persons = resource('persons');
export const employees = resource('employees');
