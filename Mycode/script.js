async function addEmployee() {
    let name = document.getElementById("empName").value;
    let role = document.getElementById("empRole").value;

    if (name === "" || role === "") {
        alert("กรุณากรอกข้อมูลให้ครบครับ");
        return;
    }

    try {
        const response = await fetch('https://localhost:7056/add-employee', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                fullName: name,
                position: role
            })
        });

        if (response.ok) {
            const result = await response.json();
            alert(result.message);
            document.getElementById("empName").value = "";
            document.getElementById("empRole").value = "";
        } else {
            alert("เกิดข้อผิดพลาดในการเชื่อมต่อ API");
        }
    } catch (error) {
        console.error("Error:", error);
        alert("เชื่อมต่อ API ไม่ได้ (ลืมรันโปรเจกต์ใน Visual Studio หรือเปล่า?)");
    }
}
async function loadEmployees() {
    try {
        const response = await fetch('https://localhost:7056/get-employees');
        const employees = await response.json();

        let tableBody = document.getElementById("employeeList");
        tableBody.innerHTML = "";

        employees.forEach(emp => {
            let row = `<tr>
                <td>${emp.fullName}</td>
                <td>${emp.position}</td>
                <td>
                    <button onclick="deleteEmployee(${emp.id})" style="background-color: red; color: white;">ลบ</button>
                </td>
            </tr>`;
            tableBody.innerHTML += row;
        });
    } catch (error) {
        console.error("Error:", error);
        alert("ไม่สามารถดึงข้อมูลได้");
    }
}
async function deleteEmployee(id) {
    if (!confirm("ยืนยันการลบ?")) return;

    try {
        const response = await fetch(`https://localhost:7056/delete-employee/${id}`, {
            method: 'DELETE'
        });

        if (response.ok) {
            alert("ลบสำเร็จ!");
            loadEmployees();
        } else {
            const err = await response.json();
            alert("ลบไม่สำเร็จ: " + err.message);
        }
    } catch (error) {
        console.error("Error:", error);
    }
}