import { useState } from 'react';
import { customerService } from '../services/api';

export default function RegisterCustomer() {
  const [form, setForm] = useState({ name: '', email: '' });
  const [result, setResult] = useState(null);
  const [error, setError] = useState(null);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError(null);
    setResult(null);
    try {
      const res = await customerService.create(form);
      setResult(res);
      setForm({ name: '', email: '' });
    } catch (err) {
      setError(err.message);
    }
  };

  return (
  <div className="max-w-lg mx-auto bg-gray-800 p-8 rounded-xl shadow-md border border-gray-700 mt-10">
    <h2 className="text-2xl font-bold text-white mb-6 border-b border-gray-700 pb-2">Registrar Nuevo Cliente</h2>
    <form onSubmit={handleSubmit} className="space-y-6">
      <div>
        <label className="block text-sm font-medium text-gray-300">Nombre Completo</label>
        <input type="text" required
          className="mt-1 block w-full rounded-md bg-gray-700 border-gray-600 text-white p-3 border focus:ring-orange-500 focus:border-orange-500"
          value={form.name} onChange={e => setForm({...form, name: e.target.value})} />
      </div>
      <div>
        <label className="block text-sm font-medium text-gray-300">Correo Electrónico</label>
        <input type="email" required
          className="mt-1 block w-full rounded-md bg-gray-700 border-gray-600 text-white p-3 border focus:ring-orange-500 focus:border-orange-500"
          value={form.email} onChange={e => setForm({...form, email: e.target.value})} />
      </div>
      <button type="submit" className="w-full bg-orange-600 text-white p-3 rounded-md hover:bg-orange-700 transition font-medium">
        Guardar Cliente
      </button>
    </form>
  </div>
  );
}