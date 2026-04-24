document.addEventListener('DOMContentLoaded', function () {
    loadCartCount();
    initAddToCartButtons();
});

function loadCartCount() {
    fetch('/Cart/Count')
        .then(r => r.json())
        .then(data => updateCartBadge(data.count))
        .catch(() => {});
}

function initAddToCartButtons() {
    document.querySelectorAll('.btn-add-cart').forEach(btn => {
        btn.addEventListener('click', function () {
            const productId = this.dataset.productId;
            const productName = this.dataset.productName;
            addToCart(productId, productName, this);
        });
    });
}

function addToCart(productId, productName, btn) {
    if (btn.disabled) return;
    const originalHTML = btn.innerHTML;
    btn.disabled = true;
    btn.classList.add('adding');
    btn.innerHTML = '<span class="btn-spinner"></span>';

    fetch('/Cart/Add', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/x-www-form-urlencoded',
            'X-Requested-With': 'XMLHttpRequest'
        },
        body: 'productId=' + encodeURIComponent(productId) + '&quantity=1'
    })
    .then(r => r.json())
    .then(data => {
        if (data.redirect) {
            window.location.href = data.redirect;
            return;
        }

        if (data.success) {
            btn.classList.remove('adding');
            btn.classList.add('added');
            btn.innerHTML = '<svg width="15" height="15" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5"><path stroke-linecap="round" stroke-linejoin="round" d="M5 13l4 4L19 7"/></svg> Eklendi!';

            updateCartBadge(data.cartCount);
            showToast(data.productName || productName, 'success');

            setTimeout(function () {
                btn.innerHTML = originalHTML;
                btn.classList.remove('added');
                btn.disabled = false;
            }, 1100);
        } else {
            btn.innerHTML = originalHTML;
            btn.classList.remove('adding');
            btn.disabled = false;
            if (data.message) showToast(data.message, 'error');
        }
    })
    .catch(function () {
        btn.innerHTML = originalHTML;
        btn.classList.remove('adding');
        btn.disabled = false;
    });
}

function updateCartBadge(count) {
    document.querySelectorAll('.cart-badge').forEach(function (badge) {
        badge.textContent = count;
        badge.style.display = count > 0 ? 'flex' : 'none';
    });
}

function showToast(message, type) {
    var existing = document.querySelector('.cart-toast');
    if (existing) existing.remove();

    var isError = type === 'error';
    var toast = document.createElement('div');
    toast.className = 'cart-toast' + (isError ? ' cart-toast-error' : '');

    var icon = isError
        ? '<svg width="17" height="17" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5"><path stroke-linecap="round" stroke-linejoin="round" d="M12 9v4m0 4h.01M10.29 3.86L1.82 18a2 2 0 001.71 3h16.94a2 2 0 001.71-3L13.71 3.86a2 2 0 00-3.42 0z"/></svg>'
        : '<svg width="17" height="17" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5"><path stroke-linecap="round" stroke-linejoin="round" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"/></svg>';

    var text = isError
        ? '<span>' + escapeHtml(message) + '</span>'
        : '<span><strong>' + escapeHtml(message) + '</strong> sepete eklendi!</span>';

    toast.innerHTML = icon + text;
    document.body.appendChild(toast);

    requestAnimationFrame(function () {
        requestAnimationFrame(function () {
            toast.classList.add('show');
        });
    });

    setTimeout(function () {
        toast.classList.remove('show');
        setTimeout(function () { toast.remove(); }, 300);
    }, 2800);
}

function escapeHtml(str) {
    return str.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
}
