function showMessage(message, type, boxId = "passwordMessage") {
    const box = document.getElementById(boxId);
    const isError = type === "error";
    box.innerHTML = `
        <div class="${isError ? 'errorBox' : 'successBox'}">
            <svg width="15" height="15" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                ${isError
                    ? '<path stroke-linecap="round" stroke-linejoin="round" d="M12 9v4m0 4h.01M10.29 3.86L1.82 18a2 2 0 001.71 3h16.94a2 2 0 001.71-3L13.71 3.86a2 2 0 00-3.42 0z" />'
                    : '<path stroke-linecap="round" stroke-linejoin="round" d="M5 13l4 4L19 7" />'
                }
            </svg>
            ${message}
        </div>`;
}

async function changePassword(UserId) {
    const oldPassword = document.getElementById("CurrentPassword").value.trim();
    const newPassword = document.getElementById("NewPassword").value.trim();
    const confirmPassword = document.getElementById("ConfirmPassword").value.trim();

    if (!oldPassword || !newPassword || !confirmPassword) {
        showMessage("Tüm alanları doldurun.", "error");
        return;
    }
    if (newPassword !== confirmPassword) {
        showMessage("Yeni şifreler eşleşmiyor.", "error");
        return;
    }
    if (oldPassword === newPassword) {
        showMessage("Yeni şifre mevcut şifreden farklı olmalı.", "error");
        return;
    }

    try {
        const response = await fetch("/Home/ChangePassword", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ Id: UserId, CurrentPassword: oldPassword, NewPassword: newPassword })
        });

        const data = await response.json();
        if (data.success) {
            showMessage(data.message, "success");
        } else {
            showMessage(data.message, "error");
        }
    } catch (error) {
        showMessage("Bir hata oluştu.", "error");
    }
}

async function UpdateProfile(UserId) {
    const birthday = document.getElementById("Birthday").value.trim();
    const fullname = document.getElementById("NameAndSurname").value.trim();

    if (!birthday || !fullname) {
        showMessage("Tüm alanları doldurun.", "error", "profileMessage");
        return;
    }

    try {
        const response = await fetch("/Home/UpdateProfile", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ Id: UserId, Birthday: birthday, NameAndSurname: fullname })
        });
        const data = await response.json();
        if (data.success) {
            showMessage(data.message, "success", "profileMessage");
        } else {
            showMessage(data.message, "error", "profileMessage");
        }
    } catch (error) {
        showMessage("Bir hata oluştu.", "error", "profileMessage");
    }
}