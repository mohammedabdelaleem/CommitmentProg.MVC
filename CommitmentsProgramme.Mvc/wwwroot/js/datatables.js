// ============================================================
// ARABIC LOCALIZATION
// ============================================================
const arabicLanguage = {
  search: "🔍 بحث :",
  lengthMenu: "إظهار _MENU_ سجل",
  zeroRecords: "لا توجد بيانات مطابقة",
  info: "عرض _START_ إلى _END_ من _TOTAL_ سجل",
  infoEmpty: "لا توجد بيانات",
  infoFiltered: "(من أصل _MAX_ سجل)",
  emptyTable: "لا توجد بيانات متاحة",
  loadingRecords: "جارٍ التحميل...",
  processing: "جارٍ المعالجة...",
  paginate: {
    first: "الأول",
    last: "الأخير",
    next: "التالي",
    previous: "السابق"
  },
  aria: {
    sortAscending: ": تفعيل لترتيب تصاعدي",
    sortDescending: ": تفعيل لترتيب تنازلي"
  }
};

// ============================================================
// SAFETY CHECK - Ensure jQuery and DataTables are loaded
// ============================================================
if (typeof jQuery === 'undefined') {
  console.error('❌ jQuery is not loaded! DataTables cannot initialize.');
} else if (typeof $.fn.DataTable === 'undefined') {
  console.error('❌ DataTables is not loaded!');
} else {
  // ============================================================
  // DATA TABLE INITIALIZATION
  // ============================================================
  $(document).ready(function () {
    // Function to check if table has data rows
    function tableHasData(table) {
      var $table = $(table);
      var $tbody = $table.find('tbody');
      if ($tbody.length === 0) return false;

      // Check for data rows (exclude no-data rows)
      var $rows = $tbody.find('tr');
      var $dataRows = $rows.not('.no-data-row');

      return $dataRows.length > 0;
    }

    // Initialize all tables with .datatable class
    $(".datatable").each(function () {
      const $table = $(this);
      const tableId = $table.attr('id') || 'datatable';

      // Skip if already initialized
      if ($.fn.DataTable.isDataTable(this)) {
        console.log('📊 Table already initialized:', tableId);
        return;
      }

      // Skip if no data
      if (!tableHasData(this)) {
        console.log('📊 Table has no data, skipping DataTable:', tableId);
        // Show empty message in table
        var colCount = $table.find('thead th').length || 1;
        $table.find('tbody').html(`
                    <tr class="no-data-row">
                        <td colspan="${colCount}" class="text-center py-4 text-muted">
                            <i class="fa-regular fa-inbox fa-2x d-block mb-2"></i>
                            لا توجد بيانات للعرض
                        </td>
                    </tr>
                `);
        return;
      }

      const tableTitle = $table.data("title") || document.title || "التقرير";
      const isRTL = $table.closest('[dir="rtl"]').length > 0 || document.documentElement.dir === "rtl";

      // Count columns
      const columnCount = $table.find('thead th').length;

      // Default configuration
      let config = {
        responsive: true,
        stateSave: true,
        stateDuration: 60 * 60 * 24, // 1 day
        lengthChange: true,
        pageLength: 10,
        lengthMenu: [5, 10, 20, 30, 50, 100],
        language: arabicLanguage,
        autoWidth: false,
        columnDefs: [
          {
            targets: 'no-sort',
            orderable: false
          },
          {
            targets: 'no-export',
            exportOptions: {
              columns: ':visible:not(.no-export)'
            }
          },
          {
            targets: '_all',
            className: 'align-middle',
            defaultContent: '' // Prevents "Requested unknown parameter" errors
          }
        ],
        dom: '<"row"<"col-sm-12 col-md-6"l><"col-sm-12 col-md-6"f>>' +
          '<"row"<"col-sm-12"tr>>' +
          '<"row"<"col-sm-12 col-md-5"i><"col-sm-12 col-md-7"p>>',
        initComplete: function () {
          // Add search placeholder
          $('.dataTables_filter input')
            .attr('placeholder', 'بحث...')
            .addClass('form-control form-control-sm');

          // Style length menu
          $('.dataTables_length select')
            .addClass('form-select form-select-sm');

          // Handle RTL for DataTables controls
          if (isRTL) {
            $('.dataTables_filter').addClass('text-end');
            $('.dataTables_length').addClass('text-end');
            $('.dataTables_info').addClass('text-end');
            $('.dataTables_paginate').addClass('text-start');
          }
        },
        drawCallback: function () {
          // Add zebra striping
          const api = this.api();
          $(api.table().body()).find('tr').each(function (index) {
            if (index % 2 === 0) {
              $(this).addClass('table-row-even');
            } else {
              $(this).addClass('table-row-odd');
            }
          });
        }
      };

   
      // Initialize DataTable
      try {
        const dataTable = $table.DataTable(config);
        $table.data('dataTable', dataTable);
        console.log('✅ Table initialized:', tableId);
      } catch (e) {
        console.warn('❌ Failed to initialize table:', tableId, e);
        // Fallback: add empty message
        var colCount = $table.find('thead th').length || 1;
        $table.find('tbody').html(`
                    <tr>
                        <td colspan="${colCount}" class="text-center py-4 text-danger">
                            <i class="fa-solid fa-triangle-exclamation fa-2x d-block mb-2"></i>
                            حدث خطأ في تهيئة الجدول
                        </td>
                    </tr>
                `);
      }
    });

    console.log('📊 DataTables initialized successfully with Arabic support');
  });

  // ============================================================
  // HELPER FUNCTIONS
  // ============================================================
  window.reloadDataTables = function () {
    $('.datatable').each(function () {
      const dt = $(this).data('dataTable');
      if (dt) {
        try {
          dt.ajax.reload(null, false);
        } catch (e) {
          console.warn('Failed to reload table:', e);
        }
      }
    });
  };

  window.refreshDataTablesResponsive = function () {
    $('.datatable').each(function () {
      const dt = $(this).data('dataTable');
      if (dt && dt.responsive) {
        try {
          dt.responsive.rebuild();
          dt.responsive.recalc();
        } catch (e) {
          console.warn('Failed to refresh responsive:', e);
        }
      }
    });
  };

  window.exportTableData = function (tableId, format) {
    const table = $('#' + tableId);
    const dt = table.data('dataTable');
    if (dt) {
      try {
        switch (format) {
          case 'excel':
            dt.button('.buttons-excel').trigger();
            break;
          case 'pdf':
            dt.button('.buttons-pdf').trigger();
            break;
          case 'print':
            dt.button('.buttons-print').trigger();
            break;
          default:
            console.warn('Unsupported export format: ' + format);
        }
      } catch (e) {
        console.warn('Failed to export:', e);
      }
    }
  };

  window.arabicLanguage = arabicLanguage;
}