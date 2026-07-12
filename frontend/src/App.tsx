import { useState, useEffect } from 'react';
import CustomerForm from './CustomerForm';
interface Customer { id: string; firstName: string; lastName: string; email: string; dateCreated: string; }
interface ApiError { error: string; message: string; }
export default function App() {
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [loading, setLoading] = useState(true);
  const [editing, setEditing] = useState<Customer | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [deleteError, setDeleteError] = useState<string | null>(null);
  const loadCustomers = () => {
    fetch('/api/customers').then((res) => res.json()).then((data) => { setCustomers(data); setLoading(false); }).catch((err) => console.error(err));
  };
  useEffect(() => { loadCustomers(); }, []);
  const closeForm = () => { setShowForm(false); setEditing(null); };
  const handleSaved = () => { closeForm(); loadCustomers(); };
  const handleDelete = async (id: string) => {
    setDeleteError(null);
    try {
      const res = await fetch(`/api/customers/${id}`, { method: 'DELETE' });
      if (!res.ok) {
        const body: ApiError = await res.json();
        setDeleteError(body.message);
        return;
      }
      loadCustomers();
    } catch {
      setDeleteError('Unable to reach the server.');
    }
  };
  return (
    <div className="app">
      <h1>Customer Management Dashboard</h1>
      <h2>Active Accounts</h2>
      {deleteError && <p className="error-banner">{deleteError}</p>}
      {loading ? <p>Loading...</p> : (
        <table className="customer-table">
          <thead>
            <tr>
              <th>Name</th>
              <th>Email</th>
              <th>Date Created</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {customers.map((c) => (
              <tr key={c.id}>
                <td>{c.lastName}, {c.firstName}</td>
                <td>{c.email}</td>
                <td>{new Date(c.dateCreated).toLocaleDateString()}</td>
                <td>
                  <div className="actions">
                    <button className="btn" onClick={() => { setEditing(c); setShowForm(true); }}>Edit</button>
                    <button className="btn btn-danger" onClick={() => handleDelete(c.id)}>Delete</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
      {showForm ? (
        <CustomerForm customer={editing ?? undefined} onSaved={handleSaved} onCancel={closeForm} />
      ) : (
        <button className="btn btn-primary add-customer-btn" onClick={() => { setEditing(null); setShowForm(true); }}>Add Customer</button>
      )}
    </div>
  );
}
