//==========================================================
// DELETE CONFIRMATION - ENHANCED
//==========================================================

// Toastr Configuration - Enhanced
toastr.options = {
  closeButton: true,
  closeHtml: '<button><i class="fa-solid fa-xmark"></i></button>',
  progressBar: true,
  positionClass: "toast-top-left",
  timeOut: 4000,
  extendedTimeOut: 2000,
  showDuration: 300,
  hideDuration: 300,
  showMethod: 'slideDown',
  hideMethod: 'slideUp',
  preventDuplicates: true,
  newestOnTop: true,
  progressBar: true,
  rtl: true
};

// Custom Toast Styles
const toastStyles = {
  success: {
    icon: 'fa-regular fa-circle-check',
    color: '#166534',
    bg: '#ecfdf5',
    border: '#bbf7d0'
  },
  error: {
    icon: 'fa-regular fa-circle-xmark',
    color: '#991b1b',
    bg: '#fef2f2',
    border: '#fecaca'
  },
  warning: {
    icon: 'fa-regular fa-triangle-exclamation',
    color: '#854d0e',
    bg: '#fffbeb',
    border: '#fde68a'
  },
  info: {
    icon: 'fa-regular fa-circle-info',
    color: '#1e3a5f',
    bg: '#eff6ff',
    border: '#bfdbfe'
  }
};

// Dark mode toast styles
const toastStylesDark = {
  success: {
    icon: 'fa-regular fa-circle-check',
    color: '#4ade80',
    bg: '#052e16',
    border: '#166534'
  },
  error: {
    icon: 'fa-regular fa-circle-xmark',
    color: '#f87171',
    bg: '#450a0a',
    border: '#991b1b'
  },
  warning: {
    icon: 'fa-regular fa-triangle-exclamation',
    color: '#fbbf24',
    bg: '#451a03',
    border: '#854d0e'
  },
  info: {
    icon: 'fa-regular fa-circle-info',
    color: '#7dd3fc',
    bg: '#0c1a2e',
    border: '#1e3a5f'
  }
};

//==========================================================
// CUSTOM TOAST FUNCTION
//==========================================================

function showToast(type, message, title = '') {
  const isDark = document.documentElement.dataset.bsTheme === 'dark';
  const styles = isDark ? toastStylesDark : toastStyles;
  const style = styles[type] || styles.info;

  const iconMap = {
    success: '✅',
    error: '❌',
    warning: '⚠️',
    info: 'ℹ️'
  };

  // Custom toast using SweetAlert2 for better UX
  // Or use Toastr with custom styling
  toastr[type](message, title || '', {
    closeButton: true,
    progressBar: true,
    timeOut: 4000,
    extendedTimeOut: 2000,
    positionClass: "toast-top-left",
    rtl: true,
    onShown: function () {
      // Add custom icon class
      const toastElement = $(this);
      toastElement.find('.toast-title').prepend(`<span class="me-1">${iconMap[type] || '📢'}</span>`);
    }
  });
}

//==========================================================
// DELETE CONFIRMATION - ENHANCED
//==========================================================

function confirmDelete({
  itemId,
  url,
  removeCallback,
  successText = "تم حذف العنصر بنجاح",
  itemName = "العنصر",
  redirectUrl = null
}) {

  const isDark = document.documentElement.dataset.bsTheme === "dark";

  // SweetAlert2 Theme
  const swalTheme = {
    background: isDark ? "#1e293b" : "#ffffff",
    color: isDark ? "#e2e8f0" : "#0f172a",
    confirmButtonColor: isDark ? "#4a8bb7" : "#1e293b",
    cancelButtonColor: isDark ? "#f87171" : "#991b1b",
    iconColor: isDark ? "#fbbf24" : "#854d0e",
    backdrop: isDark ? "rgba(15, 23, 42, 0.8)" : "rgba(0, 0, 0, 0.4)"
  };

  Swal.fire({
    title: `🗑️ هل أنت متأكد من حذف ${itemName}؟`,
    html: `
            <div style="text-align:center;padding:0.5rem 0;">
                <p style="margin-bottom:0.5rem;color:${isDark ? '#94a3b8' : '#64748b'};">
                    سيتم حذف هذا العنصر نهائياً
                </p>
                <div style="background:${isDark ? '#0f172a' : '#f1f5f9'};padding:0.75rem;border-radius:8px;margin-top:0.5rem;">
                    <span style="font-weight:600;font-size:0.9rem;">⚠️ لا يمكنك التراجع عن هذا الإجراء</span>
                </div>
            </div>
        `,
    icon: "warning",
    iconColor: swalTheme.iconColor,
    showCancelButton: true,
    confirmButtonText: "نعم، احذف",
    cancelButtonText: "إلغاء",
    reverseButtons: true,
    background: swalTheme.background,
    color: swalTheme.color,
    confirmButtonColor: swalTheme.confirmButtonColor,
    cancelButtonColor: swalTheme.cancelButtonColor,
    backdrop: swalTheme.backdrop,
    showLoaderOnConfirm: true,
    preConfirm: function () {
      return new Promise(function (resolve, reject) {
        $.ajax({
          url: url,
          type: "POST",
          data: {
            id: itemId,
            __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
          },
          success: function (response) {
            if (response.success) {
              resolve(response);
            } else {
              reject(response.message || 'حدث خطأ أثناء الحذف');
            }
          },
          error: function (xhr) {
            reject(xhr.responseJSON?.message || 'حدث خطأ في الاتصال بالخادم');
          }
        });
      });
    }
  }).then((result) => {
    if (result.isConfirmed && result.value) {
      // Success - Remove from UI
      if (removeCallback) {
        removeCallback(itemId);
      } else {
        // Default remove by data-id
        $(`tr[data-id='${itemId}']`).fadeOut(300, function () {
          $(this).remove();
          // Update table count if exists
          updateTableCount();
        });
      }

      // Show success toast
      showToast('success', successText, '✅ تم الحذف');

      // Redirect if specified
      if (redirectUrl) {
        setTimeout(function () {
          window.location.href = redirectUrl;
        }, 1500);
      }

    } else if (result.dismiss === Swal.DismissReason.cancel) {
      // Cancelled - Show info toast
      showToast('info', 'تم إلغاء عملية الحذف', 'ℹ️ معلومات');
    }
  }).catch(function (error) {
    // Error handling
    showToast('error', error || 'حدث خطأ أثناء الحذف', '❌ خطأ');
  });
}

//==========================================================
// TABLE DELETE HELPER (Admin)
//==========================================================

function deleteItem(itemId, controller, options = {}) {
  const defaultOptions = {
    itemName: 'العنصر',
    successText: 'تم حذف العنصر بنجاح',
    redirectUrl: null,
    removeCallback: null
  };

  const config = { ...defaultOptions, ...options };

  confirmDelete({
    itemId: itemId,
    url: `/Admin/${controller}/Delete`,
    itemName: config.itemName,
    successText: config.successText,
    redirectUrl: config.redirectUrl,
    removeCallback: config.removeCallback || function (id) {
      // Animate removal
      const row = $(`tr[data-id='${id}']`);
      row.css('transition', 'all 0.3s ease');
      row.css('opacity', '0.4');
      row.css('transform', 'translateX(-10px)');
      setTimeout(function () {
        row.remove();
        updateTableCount();
        updateEmptyState();
      }, 400);
    }
  });
}

//==========================================================
// BULK DELETE (Optional)
//==========================================================

function deleteSelectedItems(controller, selectedIds, options = {}) {
  if (!selectedIds || selectedIds.length === 0) {
    showToast('warning', 'الرجاء تحديد عناصر للحذف', '⚠️ تنبيه');
    return;
  }

  const isDark = document.documentElement.dataset.bsTheme === "dark";

  Swal.fire({
    title: `🗑️ حذف ${selectedIds.length} عنصر؟`,
    text: `سيتم حذف ${selectedIds.length} عنصر نهائياً`,
    icon: "warning",
    iconColor: isDark ? "#fbbf24" : "#854d0e",
    showCancelButton: true,
    confirmButtonText: "نعم، حذف الكل",
    cancelButtonText: "إلغاء",
    reverseButtons: true,
    background: isDark ? "#1e293b" : "#ffffff",
    color: isDark ? "#e2e8f0" : "#0f172a",
    confirmButtonColor: isDark ? "#f87171" : "#991b1b",
    cancelButtonColor: isDark ? "#4a8bb7" : "#1e293b"
  }).then((result) => {
    if (result.isConfirmed) {
      // Send bulk delete request
      $.ajax({
        url: `/Admin/${controller}/BulkDelete`,
        type: "POST",
        data: {
          ids: selectedIds,
          __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
        },
        success: function (response) {
          if (response.success) {
            showToast('success', `تم حذف ${selectedIds.length} عنصر بنجاح`, '✅ تم الحذف');
            // Remove all selected rows
            selectedIds.forEach(function (id) {
              $(`tr[data-id='${id}']`).fadeOut(300, function () {
                $(this).remove();
              });
            });
            updateTableCount();
            updateEmptyState();
          } else {
            showToast('error', response.message || 'حدث خطأ', '❌ خطأ');
          }
        },
        error: function () {
          showToast('error', 'حدث خطأ أثناء الحذف', '❌ خطأ');
        }
      });
    }
  });
}

//==========================================================
// HELPER FUNCTIONS
//==========================================================

// Update table row count
function updateTableCount() {
  $('.admin-table').each(function () {
    const table = $(this);
    const rowCount = table.find('tbody tr:visible').length;
    const badge = table.closest('.admin-card').find('.badge-count');
    if (badge.length) {
      badge.text(rowCount);
    }
  });
}

// Update empty state
function updateEmptyState() {
  $('.admin-table').each(function () {
    const table = $(this);
    const tbody = table.find('tbody');
    const rowCount = tbody.find('tr:visible').length;

    if (rowCount === 0) {
      // Add empty state if not exists
      if (tbody.find('.empty-state-row').length === 0) {
        const colCount = table.find('thead th').length;
        tbody.append(`
                    <tr class="empty-state-row">
                        <td colspan="${colCount}" style="text-align:center;padding:2rem 0;">
                            <i class="fa-regular fa-inbox" style="font-size:2rem;display:block;margin-bottom:0.5rem;opacity:0.4;"></i>
                            <span style="color:var(--admin-text-muted);">لا توجد بيانات لعرضها</span>
                        </td>
                    </tr>
                `);
      }
    } else {
      // Remove empty state
      tbody.find('.empty-state-row').remove();
    }
  });
}

//==========================================================
// AJAX LOADING INDICATOR
//==========================================================

$(document).ajaxStart(function () {
  // Show loading overlay (optional)
  // $('#loadingOverlay').fadeIn(200);
}).ajaxStop(function () {
  // Hide loading overlay
  // $('#loadingOverlay').fadeOut(200);
});

//==========================================================
// INITIALIZE
//==========================================================

$(document).ready(function () {
  // Update empty states on load
  updateEmptyState();

  // Add delete confirmation class to all delete buttons
  $('.btn-delete, .delete-btn').each(function () {
    const btn = $(this);
    const itemId = btn.data('id') || btn.closest('tr').data('id');
    const controller = btn.data('controller') ||
      window.location.pathname.split('/')[2] ||
      'Home';

    if (itemId && !btn.hasClass('delete-initialized')) {
      btn.addClass('delete-initialized');
      btn.on('click', function (e) {
        e.preventDefault();
        deleteItem(itemId, controller, {
          itemName: btn.data('name') || 'العنصر'
        });
      });
    }
  });
});

//==========================================================
// EXPOSE GLOBALLY
//==========================================================

window.confirmDelete = confirmDelete;
window.deleteItem = deleteItem;
window.deleteSelectedItems = deleteSelectedItems;
window.showToast = showToast;
window.updateTableCount = updateTableCount;
window.updateEmptyState = updateEmptyState;


////////////////////////////////////////////////////////////////////*

// <button onclick="deleteItem(@item.Id, 'Branches')"
//   class="btn btn-admin btn-admin-danger btn-sm"
//   title="حذف">
//   <i class="bi bi-trash3"></i>
// </button>


// <button onclick="deleteItem(@item.Id, 'Branches', { itemName: 'الفرع' })"
//   class="btn btn-admin btn-admin-danger btn-sm"
//   title="حذف">
//   <i class="bi bi-trash3"></i>
// </button>


// <button onclick="deleteItem(@item.Id, 'Branches', { 
//     itemName: 'الفرع', 
//     redirectUrl: '/Admin/Branches' 
// })" 
// class="btn btn-admin btn-admin-danger btn-sm" 
// title="حذف">
//     <i class="bi bi-trash3"></i>
// </button>


// <button onclick="deleteItem(@item.Id, 'Branches', { 
//     itemName: 'الفرع', 
//     successText: 'تم حذف الفرع بنجاح' 
// })" 
// class="btn btn-admin btn-admin-danger btn-sm" 
// title="حذف">
//     <i class="bi bi-trash3"></i>
// </button>


// <button class="btn btn-admin btn-admin-danger btn-sm btn-delete" 
//         data-id="@item.Id" 
//         data-controller="Branches" 
//         data-name="الفرع"
//         title="حذف">
//     <i class="bi bi-trash3"></i>
// </button>
////////////////////////////////////////////////////////////////////*