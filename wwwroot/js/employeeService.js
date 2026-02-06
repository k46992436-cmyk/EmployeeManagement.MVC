const apiUrl = "/api/EmployeesApi";

export async function getEmployees() {
    const response = await fetch(apiUrl);
    return await response.json();
}

export async function getEmployee(id) {
    const response = await fetch(`${apiUrl}/${id}`);
    return await response.json();
}

export async function createEmployee(employee) {
    const response = await fetch(apiUrl, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(employee)
    });
    return response.json();
}

export async function updateEmployee(id, employee) {
    await fetch(`${apiUrl}/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(employee)
    });
}

export async function deleteEmployee(id) {
    await fetch(`${apiUrl}/${id}`, { method: "DELETE" });
}
