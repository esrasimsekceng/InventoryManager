// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Global modal kapatma fonksiyonu
window.closeAllModals = function () {
    $('.modal.show').each(function () {
        $(this).modal('hide');
    });
};

// ESC tuşu ile tüm modalları kapatma
$(document).on('keydown', function (e) {
    if (e.key === 'Escape') {
        window.closeAllModals();
    }
});

// Modal backdrop click ile kapatma
$(document).on('click', '.modal', function (e) {
    if (e.target === this) {
        $(this).modal('hide');
    }
});

// Data-dismiss butonları için ekstra güvence
$(document).on('click', '[data-dismiss="modal"]', function (e) {
    var modal = $(this).closest('.modal');
    if (modal.length) {
        modal.modal('hide');
    }
});

// Loading spinner için yardımcı fonksiyonlar
window.showButtonLoading = function (buttonSelector, loadingText) {
    var btn = $(buttonSelector);
    btn.data('original-text', btn.html());
    btn.prop('disabled', true).html('<i class="fas fa-spinner fa-spin"></i> ' + (loadingText || 'Yükleniyor...'));
};

window.hideButtonLoading = function (buttonSelector) {
    var btn = $(buttonSelector);
    var originalText = btn.data('original-text');
    if (originalText) {
        btn.prop('disabled', false).html(originalText);
    }
};

// Logout form submission
$(document).ready(function () {
    $('#logoutLink').on('click', function (e) {
        e.preventDefault();
        $('#logoutForm').submit();
    });
});

// Genel alert fonksiyonları
window.showSuccessAlert = function (title, message, timer) {
    Swal.fire({
        icon: 'success',
        title: title || 'Başarılı!',
        text: message,
        timer: timer || 2000,
        showConfirmButton: false,
        timerProgressBar: true
    });
};

window.showErrorAlert = function (title, message) {
    Swal.fire({
        icon: 'error',
        title: title || 'Hata!',
        text: message,
        confirmButtonText: 'Tamam'
    });
};

window.showWarningAlert = function (title, message) {
    Swal.fire({
        icon: 'warning',
        title: title || 'Uyarı!',
        text: message,
        confirmButtonText: 'Tamam'
    });
};

// Confirmation dialog
window.showConfirmDialog = function (title, message, confirmText, cancelText) {
    return Swal.fire({
        title: title || 'Emin misiniz?',
        text: message,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: confirmText || 'Evet',
        cancelButtonText: cancelText || 'İptal'
    });
};

// Form validation helpers
window.validateRequired = function (selector, message) {
    var element = $(selector);
    var value = element.val().trim();

    if (!value) {
        element.addClass('is-invalid');
        showErrorAlert('Validasyon Hatası', message || 'Bu alan zorunludur.');
        element.focus();
        return false;
    } else {
        element.removeClass('is-invalid').addClass('is-valid');
        return true;
    }
};

window.validateNumber = function (selector, min, max, message) {
    var element = $(selector);
    var value = parseInt(element.val());

    if (isNaN(value) || value < (min || 0) || (max && value > max)) {
        element.addClass('is-invalid');
        showErrorAlert('Validasyon Hatası', message || 'Lütfen geçerli bir sayı girin.');
        element.focus();
        return false;
    } else {
        element.removeClass('is-invalid').addClass('is-valid');
        return true;
    }
};

// Number input helpers
$(document).on('keypress', 'input[type="number"]', function (e) {
    // Sadece rakam, backspace, delete, tab, escape, enter tuşlarına izin ver
    if ($.inArray(e.keyCode, [46, 8, 9, 27, 13, 110, 190]) !== -1 ||
        // Ctrl+A, Ctrl+C, Ctrl+V, Ctrl+X için izin ver
        (e.keyCode === 65 && e.ctrlKey === true) ||
        (e.keyCode === 67 && e.ctrlKey === true) ||
        (e.keyCode === 86 && e.ctrlKey === true) ||
        (e.keyCode === 88 && e.ctrlKey === true) ||
        // Ok tuşları (home, end, left, right)
        (e.keyCode >= 35 && e.keyCode <= 39)) {
        return;
    }
    // Eğer sayı değilse engelle
    if ((e.shiftKey || (e.keyCode < 48 || e.keyCode > 57)) && (e.keyCode < 96 || e.keyCode > 105)) {
        e.preventDefault();
    }
});

// Otomatik form temizleme
window.clearForm = function (formSelector) {
    var form = $(formSelector);
    form[0].reset();
    form.find('.is-invalid, .is-valid').removeClass('is-invalid is-valid');
    form.find('input[type="hidden"]').val('');
};

// Table row highlight animation
window.highlightTableRow = function (rowSelector, className, duration) {
    var row = $(rowSelector);
    row.addClass(className || 'table-success');
    setTimeout(function () {
        row.removeClass(className || 'table-success');
    }, duration || 2000);
};