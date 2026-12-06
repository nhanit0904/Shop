// Tự submit form lọc khi người dùng thay đổi một ô lọc / sắp xếp
document.addEventListener('change', e => {
    const el = e.target;
    if (el.matches('[data-autosubmit]')) {
        (el.form || document.getElementById(el.getAttribute('form'))).requestSubmit();
    }
});

// Ẩn thông báo (toast) sau 2 giây
const toast = document.getElementById('toast');
if (toast && toast.classList.contains('show')) {
    setTimeout(() => toast.classList.remove('show'), 2200);
}

// Trang thanh toán: hiện khung chi tiết theo phương thức đã chọn
function syncPayPanels() {
    const checked = document.querySelector('input[name="Input.PaymentMethod"]:checked');
    document.querySelectorAll('[data-pay-panel]').forEach(p =>
        p.classList.toggle('d-none', !checked || p.dataset.payPanel !== checked.value));
}
document.querySelectorAll('input[name="Input.PaymentMethod"]').forEach(r => r.addEventListener('change', syncPayPanels));
syncPayPanels();
