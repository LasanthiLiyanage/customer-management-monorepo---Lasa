import { useState, useEffect } from 'react';
interface Customer { id: string; firstName: string; lastName: string; email: string; dateCreated: string; }
export default function App() {
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [loading, setLoading] = useState(true);
  useEffect(() => {
    fetch('/api/customers').then((res) => res.json()).then((data) => { setCustomers(data); setLoading(false); }).catch((err) => console.error(err));
  }, []);
  return (
    <div style={{ padding: '2rem', fontFamily: 'sans-serif' }}>
      <h1>Customer Management Dashboard</h1>
      <h2>Active Accounts</h2>
      {loading ? <p>Loading...</p> : <ul>{customers.map((c) => <li key={c.id}>{c.lastName}, {c.firstName} — {c.email}</li>)}</ul>}
    </div>
  );
}
