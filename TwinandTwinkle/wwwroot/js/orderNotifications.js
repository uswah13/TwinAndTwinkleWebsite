"use strict";

// Create SignalR connection
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/orderHub")
    .build();

// Start connection
connection.start()
    .then(() => {
        console.log("Connected to OrderHub");
    })
    .catch(err => console.error(err.toString()));

// Receive notification
connection.on("ReceiveOrderNotification", function (message) {
    showToast(message);
});

// Bootstrap toast function (TOP of page)
function showToast(message) {
    const container = document.getElementById("orderToastContainer");
    if (!container) return;

    const toastEl = document.createElement("div");
    toastEl.className = "toast align-items-center text-bg-success border-0 mb-2";
    toastEl.setAttribute("role", "alert");
    toastEl.setAttribute("aria-live", "assertive");
    toastEl.setAttribute("aria-atomic", "true");

    toastEl.innerHTML = `
        <div class="d-flex">
            <div class="toast-body fw-semibold">
                ${message}
            </div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto"
                    data-bs-dismiss="toast"></button>
        </div>
    `;

    container.appendChild(toastEl);

    const toast = new bootstrap.Toast(toastEl, {
        autohide: false
    });


    toast.show();

    toastEl.addEventListener("hidden.bs.toast", () => {
        toastEl.remove();
    });
}
