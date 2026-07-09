import { useState } from 'react';
import { orderService } from '../services/api';

export default function SearchOrder() {
  const [searchId, setSearchId] = useState('');
  const [result, setResult] = useState(null);
  const [error, setError] = useState(null);

  const handleSearch = async (e) => {
    e.preventDefault();
    setError(null);
    setResult(null);
    try {
      const res = await orderService.getById(searchId);
      if (res) {
        setResult(res);
      } else {
        setError('La orden especificada no existe en la base de datos.');
      }
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <div className="max-w-2xl mx-auto bg-gray-800 p-8 rounded-xl shadow-md border border-gray-700 mt-10">
    <h2 className="text-2xl font-bold text-white mb-6 border-b border-gray-700 pb-2">Rastrear Orden de Compra</h2>
    <form onSubmit={handleSearch} className="mb-8">
        <label className="block text-sm font-medium text-gray-300 mb-2">Order ID</label>
        <div className="flex rounded-md shadow-sm">
        <input type="number" required
            className="flex-1 rounded-none rounded-l-md bg-gray-700 border-gray-600 text-white p-3 border focus:ring-orange-500 focus:border-orange-500"
            placeholder="Ingrese el número de orden..."
            value={searchId} onChange={e => setSearchId(e.target.value)} />
        <button type="submit" className="inline-flex items-center px-6 rounded-r-md border border-l-0 border-orange-600 bg-orange-600 text-white hover:bg-orange-700 font-medium transition">
            Buscar
        </button>
        </div>
    </form>

    {error && <p className="text-red-400 bg-red-900/20 p-4 rounded-md">{error}</p>}
    
    {result && (
        <div className="bg-gray-900 p-6 rounded-lg border border-gray-700">
        <h3 className="text-lg font-semibold text-white mb-4">Detalles de la Orden #{result.id}</h3>
        <div className="grid grid-cols-2 gap-4 text-sm">
            <div>
            <p className="text-gray-400">ID de Cliente</p>
            <p className="font-medium text-white">{result.customerId}</p>
            </div>
            <div>
            <p className="text-gray-400">Estado</p>
            <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-blue-900/50 text-blue-200">
                {result.status}
            </span>
            </div>
            <div>
            <p className="text-gray-400">Monto Total</p>
            <p className="font-medium text-white">${result.total}</p>
            </div>
            <div>
            <p className="text-gray-400">Fecha de Creación</p>
            <p className="font-medium text-white">{new Date(result.createdAt).toLocaleString()}</p>
            </div>
        </div>
        </div>
    )}
    </div>
  );
}