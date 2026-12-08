async function apiGet(path) {
    const response = await axios.get(path)
    return response.data;
}
async function apiPost(path, data) {
    const response = await axios.post(path,data);
    return response.data;
}
function getSquares() {
    return apiGet('/text-objects');
}
function addSquare(person) {
    return apiPost('/text-objects', person);
}