import { errorHandling } from '../lib/utilities/errorHandling.js';
import * as http from '../lib/utilities/httpClient.js';

const loginForm = document.querySelector('#login-form');
const logoutButton = document.querySelector('#logout');
const regsterForm = document.querySelector('#register-form');

const handleLogin = async (e) => {
	e.preventDefault();

	const formInfo = Object.fromEntries(new FormData(e.target).entries());

	const res = await http.post('login?useCookies=true', {
		email: formInfo.loginEmail,
		password: formInfo.loginPassword,
	});

	if (res.status === 200) {
		alert('Successful login');
	} else {
		alert('Email and/or Password was incorrect');
	}
};

const handleLogout = async () => {
	const res = await http.post('accounts/logout', {});
	alert('You are loged out');
	location.href = '';
};

const handleRegistration = async (e) => {
	e.preventDefault();

	const formInfo = Object.fromEntries(new FormData(e.target).entries());

	const res = await http.post('accounts/register', {
		firstName: formInfo.registerFirstName,
		lastName: formInfo.registerLastName,
		email: formInfo.registerEmail,
		password: formInfo.registerPassword,
	});

	errorHandling(res, () => {
		alert('Successful registration');
	});
};

loginForm.addEventListener('submit', handleLogin);
logoutButton.addEventListener('click', handleLogout);
regsterForm.addEventListener('submit', handleRegistration);
