function confirmDelete(id, name) {
    document.getElementById("modalTitle").textContent = '"' + name + '" silinecek';
    document.getElementById("deleteForm").action = "/Product/DeleteProduct/" + id;
    document.getElementById("deleteModal").classList.add("open");
}

function closeModal() {
    document.getElementById("deleteModal").classList.remove("open");
}

document.getElementById("deleteModal").addEventListener("click", function (e) {
    if (e.target === this) closeModal();
});
