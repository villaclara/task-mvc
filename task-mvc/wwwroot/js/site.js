///* Add interactivity for client side.
// * like Inline Edit, Delete, Update rows
// */
document.addEventListener("click", async function (e) {
    const target = e.target;

    if (target.classList.contains("editBtn")) {
        const row = target.closest("tr");

        // Switch to edit mode
        if (target.textContent === "Edit") {
            row.querySelectorAll(".editable").forEach(td => {
                const value = td.textContent.trim();
                td.innerHTML = `<input type="text" value="${value}" class="form-control form-control-sm"/>`;
                const input = td.querySelector("input");

                // Attach validation events
                input.addEventListener("input", () => validateRow(row));
                input.addEventListener("blur", () => validateRow(row));
            });

            // Run initial validation
            validateRow(row);

            target.textContent = "Save";

        } else {
            // Save changes
            if (target.disabled) return; // prevent saving if invalid

            const id = row.dataset.id;
            const updatedData = {};

            row.querySelectorAll(".editable").forEach(td => {
                const input = td.querySelector("input");
                if (!input) return;

                let value = input.value.trim();
                const field = td.dataset.field;

                // Convert types
                if (field === "Married") value = value.toLowerCase() === "true";
                if (field === "Salary") value = parseFloat(value);
                if (field === "BirthDate") value = value; // keep as string for JSON

                updatedData[field] = value;
            });

            // Send AJAX
            fetch(`/Contact/Update/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(updatedData)
            })
                .then(res => {
                    if (res.ok) { // Update row UI
                        row.querySelectorAll(".editable").forEach(td => {
                            td.textContent = updatedData[td.dataset.field];
                        });
                        target.textContent = "Edit";
                    }
                    else {
                        alert("Failed to save changes.");
                    }
                });
        }
    }

    // Handle Delete
    if (target.classList.contains("deleteBtn")) {
        if (!confirm("Are you sure you want to delete this record?")) return;
        const row = target.closest("tr");
        const id = row.dataset.id;

        fetch(`/Contact/Delete/${id}`, { method: "POST" })
            .then(res => {
                if (res.ok) {
                    row.remove();
                } else {
                    alert("Failed to delete record.");
                }
            });
    }
});



// --- Validation functions ---
function validateField(input, field) {
    let value = input.value.trim();
    let errorMessage = "";

    switch (field) {
        case "Phone":
            if (!/^[\d\+\-\s]{7,20}$/.test(value)) {
                errorMessage = "Phone must be 7-20 digits (+, -, spaces allowed).";
            }
            break;

        case "Married":
            if (!/^(true|false)$/i.test(value)) {
                errorMessage = "Married must be 'true' or 'false'.";
            }
            break;

        case "Salary":
            const salary = parseFloat(value);
            if (isNaN(salary) || salary < 0) {
                errorMessage = "Salary must be a non-negative number.";
            }
            break;

        case "BirthDate":
            if (!/^\d{4}-\d{2}-\d{2}$/.test(value)) {
                errorMessage = "BirthDate must be in YYYY-MM-DD format.";
            }
            break;

        default:
            if (value.length === 0) {
                errorMessage = `${field} cannot be empty.`;
            }
            break;
    }

    // Display or clear error
    let errorSpan = input.parentNode.querySelector(".error-text");
    if (!errorSpan) {
        errorSpan = document.createElement("small");
        errorSpan.classList.add("error-text", "text-danger");
        input.parentNode.appendChild(errorSpan);
    }

    if (errorMessage) {
        input.classList.add("is-invalid");
        errorSpan.textContent = errorMessage;
        return false;
    } else {
        input.classList.remove("is-invalid");
        errorSpan.textContent = "";
        return true;
    }
}

function validateRow(row) {
    let isValid = true;
    row.querySelectorAll(".editable input").forEach(input => {
        const field = input.parentNode.dataset.field;
        const fieldValid = validateField(input, field);
        if (!fieldValid) isValid = false;
    });

    // Disable or enable Save button
    const saveBtn = row.querySelector(".editBtn");
    if (saveBtn) {
        saveBtn.disabled = !isValid;
    }
}
