// ===== CONFIRM DELETE =====
document.addEventListener("DOMContentLoaded", function () {

    const dangerButtons = document.querySelectorAll(".btn-danger");

    dangerButtons.forEach(btn => {
        btn.addEventListener("click", function (e) {
            const ok = confirm("Are you sure you want to delete this item?");
            if (!ok) {
                e.preventDefault();
            }
        });
    });

});

// ===== SIMPLE CART ALERT =====
function addedToCart() {
    alert("Product added to cart successfully!");
}

// ===== SIMPLE LOADER (OPTIONAL) =====
function showLoader() {
    const loader = document.getElementById("loader");
    if (loader) loader.style.display = "block";
}
