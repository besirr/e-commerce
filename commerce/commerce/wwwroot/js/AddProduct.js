async function loadSubcategories(parentId) {
    const subSelect = document.getElementById("subCategory");
    subSelect.innerHTML = '<option value="">Yükleniyor...</option>';

    if (!parentId) {
        subSelect.innerHTML = '<option value="">-- Önce ana kategori seç --</option>';
        return;
    }

    const response = await fetch(`/Product/GetSubcategories?parentId=${parentId}`);
    const data = await response.json();

    if (data.length === 0) {
        subSelect.innerHTML = '<option value="">Bu kategoride alt kategori yok</option>';
    } else {
        subSelect.innerHTML = '<option value="">-- Alt Kategori Seç --</option>';
        data.forEach(sub => {
            const option = document.createElement("option");
            option.value = sub.id;
            option.textContent = sub.categoryName;
            subSelect.appendChild(option);
        });
    }
}

function previewImage(input) {
    const preview = document.getElementById("imagePreview");
    const area = document.getElementById("fileUploadArea");
    if (input.files && input.files[0]) {
        const reader = new FileReader();
        reader.onload = function (e) {
            preview.src = e.target.result;
            preview.style.display = "block";
            area.style.display = "none";
        };
        reader.readAsDataURL(input.files[0]);
    }
}

document.getElementById("isActiveToggle").addEventListener("change", function () {
    const text = document.getElementById("toggleText");
    text.textContent = this.checked ? "Aktif — Satışa açık" : "Pasif — Satışa kapalı";
});
