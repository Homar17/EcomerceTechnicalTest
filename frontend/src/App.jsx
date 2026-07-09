import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import Navbar from './components/Navbar';
import RegisterCustomer from './pages/RegisterCustomer';
import CreateOrder from './pages/CreateOrder';
import SearchOrder from './pages/SearchOrder';

function App() {
  return (
    <Router>
      <div className="min-h-screen bg-gray-900">
        <Navbar />
        <main className="p-4 sm:p-6 lg:p-8">
          <Routes>
            <Route path="/" element={<RegisterCustomer />} />
            <Route path="/ordenar" element={<CreateOrder />} />
            <Route path="/rastrear" element={<SearchOrder />} />
          </Routes>
        </main>
      </div>
    </Router>
  );
}

export default App;