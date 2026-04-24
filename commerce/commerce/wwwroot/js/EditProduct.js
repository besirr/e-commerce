const currentCategoryId = parseInt(document.getElementById("subCategory").dataset.current);

async function loadSubcategories(parentId, selectValue) {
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
            if (sub.id === (selectValue || currentCategoryId)) option.selected = true;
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
    document.getElementById("toggleText").textContent = this.checked ? "Aktif — Satışa açık" : "Pasif — Satışa kapalı";
});

window.addEventListener("DOMContentLoaded", function () {
    const parentSelect = document.getElementById("parentCategory");
    if (parentSelect.value) {
        loadSubcategories(parentSelect.value, currentCategoryId);
    }
});
