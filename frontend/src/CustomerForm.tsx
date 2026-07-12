import { useState } from 'react';
interface Customer { id: string; firstName: string; lastName: string; email: string; dateCreated: string; }
interface ApiError { error: string; message: string; }
interface CustomerFormProps { customer?: Customer; onSaved: () => void; onCancel: () => void; }
export default function CustomerForm({ customer, onSaved, onCancel }: CustomerFormProps) {
  const isEdit = !!customer;
  const [firstName, setFirstName] = useState(customer?.firstName ?? '');
  const [lastName, setLastName] = useState(customer?.lastName ?? '');
  const [email, setEmail] = useState(customer?.email ?? '');
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    setError(null);
    try {
      const res = await fetch(isEdit ? `/api/customers/${customer!.id}` : '/api/customers', {
        method: isEdit ? 'PUT' : 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ firstName, lastName, email }),
      });
      if (!res.ok) {
        const body: ApiError = await res.json();
        setError(body.message);
        return;
      }
      onSaved();
    } catch {
      setError('Unable to reach the server.');
    } finally {
      setSubmitting(false);
    }
  };
  return (
    <form onSubmit={handleSubmit} className="customer-form">
      <label className="form-field">First Name<input value={firstName} onChange={(e) => setFirstName(e.target.value)} /></label>
      <label className="form-field">Last Name<input value={lastName} onChange={(e) => setLastName(e.target.value)} /></label>
      <label className="form-field">Email<input type="email" value={email} onChange={(e) => setEmail(e.target.value)} /></label>
      {error && <p className="error-banner">{error}</p>}
      <div className="form-actions">
        <button type="submit" className="btn btn-primary" disabled={submitting}>{isEdit ? 'Save' : 'Create'}</button>
        <button type="button" className="btn" onClick={onCancel} disabled={submitting}>Cancel</button>
      </div>
    </form>
  );
}
