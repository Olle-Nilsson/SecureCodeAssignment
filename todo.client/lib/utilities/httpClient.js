import { settings } from './settings.js';

export const get = async (endpoint) => {
	const url = `${settings.apiUrl}/${endpoint}`;

	try {
		const response = await fetch(url, {
			method: 'GET',
			mode: 'cors',
			credentials: 'include',
			headers: {
				'Content-Type': 'application/json',
			},
		});

		return response;
	} catch (error) {
		return error;
	}
};

export const post = async (endpoint, data) => {
	const url = `${settings.apiUrl}/${endpoint}`;

	try {
		const response = await fetch(url, {
			method: 'POST',
			mode: 'cors',
			credentials: 'include',
			headers: {
				'Content-Type': 'application/json',
			},
			body: JSON.stringify(data),
		});

		return response;
	} catch (error) {
		return error;
	}
};

export const remove = async (endpoint) => {
	const url = `${settings.apiUrl}/${endpoint}`;

	try {
		const response = await fetch(url, {
			method: 'DELETE',
			mode: 'cors',
			credentials: 'include',
			headers: {
				'Content-Type': 'application/json',
			},
		});

		return response;
	} catch (error) {
		return error;
	}
};
