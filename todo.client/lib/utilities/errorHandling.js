export const errorHandling = (response, successFunction) => {
	switch (response.status) {
		case 200:
		case 201:
		case 204:
			successFunction();
			break;
		case 400:
			alert('Input not valid');
			break;
		case 401:
			alert('You need to login');
			break;
		case 403:
			alert('You need to be an Admin');
			break;
		case 429:
			alert('To many requests, try again later');
			break;
		default:
			alert(response);
			console.log(response);
			break;
	}
};
