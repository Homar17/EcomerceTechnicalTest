import { Link, useLocation } from 'react-router-dom';

export default function Navbar() {
  const location = useLocation();

  const isActive = (path) => {
    return location.pathname === path ? "bg-orange-700 text-white" : "text-blue-100 hover:bg-blue-600 hover:text-white";
  };

  return (
    <nav className="bg-orange-600 shadow-lg">
      <div className="max-w-7xl mx-auto px-4">
        <div className="flex items-center justify-between h-16">
          <div className="flex items-center">
            <span className="font-bold text-white text-xl">Toka TechnicalTest</span>
            <div className="ml-10 flex items-baseline space-x-4">
              <Link to="/" className={`px-3 py-2 rounded-md text-sm font-medium transition ${isActive('/')}`}>
                Nuevo Cliente
              </Link>
              <Link to="/ordenar" className={`px-3 py-2 rounded-md text-sm font-medium transition ${isActive('/ordenar')}`}>
                Procesar Compra
              </Link>
              <Link to="/rastrear" className={`px-3 py-2 rounded-md text-sm font-medium transition ${isActive('/rastrear')}`}>
                Rastrear Orden
              </Link>
            </div>
          </div>
        </div>
      </div>
    </nav>
  );
}