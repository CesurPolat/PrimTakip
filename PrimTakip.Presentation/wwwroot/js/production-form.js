const employeeSelect = document.getElementById('EmployeeId');
const departmentSelect = document.getElementById('Department');

if (employeeSelect && departmentSelect) {
    const useEmployeeDepartment = () => {
        departmentSelect.value = employeeSelect.selectedOptions[0]?.dataset.department ?? '';
    };

    if (!departmentSelect.value) {
        useEmployeeDepartment();
    }

    employeeSelect.addEventListener('change', useEmployeeDepartment);
}
