// ============================================================
// GLOBAL DRAFT CHECK
// ============================================================

const DraftChecker = {
  // ============================================================
  // Check for drafts on page load
  // ============================================================

  checkForDrafts: function () {
    if (typeof DraftManager === 'undefined') {
      console.warn('DraftManager not available');
      return;
    }

    var userId = DraftManager.getUserId();
    if (!userId) return;

    var allDrafts = DraftManager.getAll();

    if (allDrafts.length === 0) {
      $('#globalDraftNotification').hide();
      return;
    }

    // Sort by timestamp (newest first)
    allDrafts.sort(function (a, b) {
      return new Date(b.timestamp) - new Date(a.timestamp);
    });

    // Show the most recent draft
    var draft = allDrafts[0];
    var count = draft.commitmentCount || 0;

    // Don't show if we're already on the create page for this draft
    var currentPath = window.location.pathname;
    if (currentPath.includes('/Create')) {
      var currentPlanId = parseInt($('#planId').val()) || 0;
      var currentPlanDate = $('#planDate').val();

      // If we're already on the correct create page, don't show global notification
      if ((draft.planId > 0 && draft.planId === currentPlanId) ||
        (draft.planDate && draft.planDate === currentPlanDate)) {
        return;
      }
    }

    // Don't show if we're on the print page
    if (currentPath.includes('/Print')) {
      return;
    }

    $('#draftInfoText').html(
      'التاريخ: <strong>' + draft.planDate + '</strong>' +
      ' | التزامات: <strong>' + count + '</strong>'
    );

    // Set continue button link
    var url = '/DailyPlan/Create';
    if (draft.planId > 0) {
      url += '/' + draft.planId;
    } else {
      url += '?date=' + draft.planDate;
    }
    $('#draftContinueBtn').attr('href', url);

    // Store draft info for discard
    $('#globalDraftNotification').data('draftKey', draft.key);
    $('#globalDraftNotification').data('planId', draft.planId);
    $('#globalDraftNotification').data('planDate', draft.planDate);
    $('#globalDraftNotification').data('commitmentCount', count);
    $('#globalDraftNotification').data('timestamp', draft.timestamp);

    // Show the notification with animation
    $('#globalDraftNotification').fadeIn(300);
  },

  // ============================================================
  // Discard draft
  // ============================================================

  discardDraft: function (planId, planDate) {
    if (typeof DraftManager === 'undefined') return;

    Swal.fire({
      title: '🗑️ تجاهل المسودة؟',
      html: `
                <div style="text-align:right;direction:rtl;">
                    <p>سيتم حذف جميع البيانات غير المحفوظة نهائياً</p>
                    <p style="font-size:14px;color:#888;">لا يمكن التراجع عن هذا الإجراء</p>
                </div>
            `,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#6c757d',
      confirmButtonText: 'نعم، تجاهل',
      cancelButtonText: 'إلغاء'
    }).then((result) => {
      if (result.isConfirmed) {
        DraftManager.delete(planId, planDate);
        $('#globalDraftNotification').fadeOut(300);
        toastr.success('تم تجاهل المسودة');

        // If on create page, refresh to load server data
        if (window.location.pathname.includes('/Create')) {
          location.reload();
        }
      }
    });
  },

  // ============================================================
  // Delete all drafts (for logout)
  // ============================================================

  deleteAllDrafts: function () {
    if (typeof DraftManager === 'undefined') return;
    DraftManager.deleteAll();
    $('#globalDraftNotification').fadeOut(300);
  }
};

// ============================================================
// Initialize on page load
// ============================================================
$(document).ready(function () {
  // Check for drafts after page loads
  setTimeout(function () {
    DraftChecker.checkForDrafts();
  }, 1000);

  // Event: Discard draft
  $('#draftDiscardBtn').on('click', function () {
    var planId = $('#globalDraftNotification').data('planId');
    var planDate = $('#globalDraftNotification').data('planDate');
    DraftChecker.discardDraft(planId, planDate);
  });

  // Event: Close notification
  $('#draftCloseBtn').on('click', function () {
    $('#globalDraftNotification').fadeOut(300);
  });

  // Event: Continue to draft
  $('#draftContinueBtn').on('click', function (e) {
    // Allow navigation
  });
});

// ============================================================
// EXPOSE GLOBALLY
// ============================================================
window.DraftChecker = DraftChecker;