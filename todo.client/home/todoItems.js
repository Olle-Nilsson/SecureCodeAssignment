import { errorHandling } from '../lib/utilities/errorHandling.js';
import * as http from '../lib/utilities/httpClient.js';

const loadTotoButton = document.querySelector('#load-todo-items');
const todoItemsList = document.querySelector('#todo-item-list');
const todoItemFrom = document.querySelector('#add-todo-item');

const handleLoadTodoItems = async () => {
	const res = await http.get('todoitems');

	errorHandling(res, async () => {
		const response = await res.json();
		loadTodoItems(response.data);
	});
};

const handleRemoveTodoItem = async (e) => {
	const id = e.target.getAttribute('itemid');
	if (!id) return;

	const res = await http.remove(`todoitems/${id}`);

	errorHandling(res, () => {
		todoItemsList.removeChild(e.target.parentElement);
	});
};

const loadTodoItems = (data) => {
	todoItemsList.innerHTML = data
		.map(
			(item) =>
				`<li><p>${item.value}</p><button itemid="${item.id}">Remove</button></li>`
		)
		.join('');
};

const handleTodoItemForm = async (e) => {
	e.preventDefault();

	const formInfo = Object.fromEntries(new FormData(e.target).entries());

	const res = await http.post('todoitems', { value: formInfo.todoValue });

	errorHandling(res, () => {
		alert('Item added');
		handleLoadTodoItems();
	});
};

loadTotoButton.addEventListener('click', handleLoadTodoItems);
todoItemsList.addEventListener('click', handleRemoveTodoItem);
todoItemFrom.addEventListener('submit', handleTodoItemForm);
