import { useState } from 'react';
import { orderService } from '../services/api';

export default function CreateOrder() {
  const [form, setForm] = useState({ customerId: '', productId: '1', quantity: '1' });
  const [result, setResult] = useState(null);
  const [error, setError] = useState(null);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError(null);
    setResult(null);
    try {
      const payload = {
        customerId: parseInt(form.customerId),
        productId: parseInt(form.productId),
        quantity: parseInt(form.quantity)
      };
      const res = await orderService.create(payload);
      setResult(res);
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <div className="max-w-lg mx-auto bg-gray-800 p-8 rounded-xl shadow-md border border-gray-700 mt-10">
    <h2 className="text-2xl font-bold text-white mb-6 border-b border-gray-700 pb-2">Procesar Nueva Compra</h2>
    <form onSubmit={handleSubmit} className="space-y-6">
        <div>
        <label className="block text-sm font-medium text-gray-300">Customer ID</label>
        <input type="number" required
            className="mt-1 block w-full rounded-md bg-gray-700 border-gray-600 text-white p-3 border focus:ring-orange-500 focus:border-orange-500"
            value={form.customerId} onChange={e => setForm({...form, customerId: e.target.value})} />
        </div>
        <div className="grid grid-cols-2 gap-6">
        <div>
            <label className="block text-sm font-medium text-gray-300">Product ID</label>
            <input type="number" required
            className="mt-1 block w-full rounded-md bg-gray-700 border-gray-600 text-white p-3 border focus:ring-orange-500 focus:border-orange-500"
            value={form.productId} onChange={e => setForm({...form, productId: e.target.value})} />
        </div>
        <div>
            <label className="block text-sm font-medium text-gray-300">Cantidad</label>
            <input type="number" required min="1" max="50"
            className="mt-1 block w-full rounded-md bg-gray-700 border-gray-600 text-white p-3 border focus:ring-orange-500 focus:border-orange-500"
            value={form.quantity} onChange={e => setForm({...form, quantity: e.target.value})} />
        </div>
        </div>
        <button type="submit" className="w-full bg-green-600 text-white p-3 rounded-md hover:bg-green-700 transition font-medium">
        Simular Pago y Crear Orden
        </button>
    </form>
    {error && <p className="mt-4 text-red-400 bg-red-900/20 p-3 rounded">{error}</p>}
    {result && <p className="mt-4 text-green-400 bg-green-900/20 p-3 rounded font-semibold">Orden Procesada. Order ID: {result.orderId}</p>}
    </div>
  );
}