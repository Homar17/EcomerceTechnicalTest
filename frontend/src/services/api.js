const API_URL = 'http://localhost:5000/api/v1';

export const customerService = {
    create: async (customerData) => {
        const response = await fetch(`${API_URL}/customers`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(customerData)
        });
        
        if (!response.ok) {
            const error = await response.json();
            throw new Error(error.message || 'Error al registrar el cliente');
        }
        return response.json();
    }
};

export const orderService = {
    create: async (orderData) => {
        const response = await fetch(`${API_URL}/orders`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(orderData)
        });

        if (!response.ok) {
            const error = await response.json();
            throw new Error(error.message || 'Error al procesar la orden');
        }
        return response.json();
    },

    getById: async (id) => {
        const response = await fetch(`${API_URL}/orders/${id}`);
        
        if (!response.ok) {
            if (response.status === 404) return null;
            throw new Error('Error al consultar la orden');
        }
        return response.json();
    }
};