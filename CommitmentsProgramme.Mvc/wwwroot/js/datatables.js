// datatables.js - Fixed Version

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
// SAFETY CHECK - Ensure jQuery is loaded
// ============================================================
if (typeof jQuery === 'undefined') {
    console.error('❌ jQuery is not loaded! DataTables cannot initialize.');
} else {
    // ============================================================
    // DATA TABLE INITIALIZATION
    // ============================================================
    $(document).ready(function () {
        // Initialize all tables with .datatable class
        $(".datatable").each(function () {
            const $table = $(this);
            const tableTitle = $table.data("title") || document.title || "التقرير";
            const isRTL = $table.closest('[dir="rtl"]').length > 0 || document.documentElement.dir === "rtl";

            // Check if table has data
            const hasData = $table.find('tbody tr').length > 0;

            // Default configuration
            let config = {
                responsive: {
                    details: {
                        display: $.fn.dataTable.Responsive.display.modal({
                            header: function (row) {
                                return 'تفاصيل السجل';
                            }
                        }),
                        renderer: $.fn.dataTable.Responsive.renderer.tableAll({
                            tableClass: 'table table-bordered table-striped mb-0'
                        })
                    }
                },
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
                        className: 'align-middle'
                    }
                ],
                dom: '<"row"<"col-sm-12 col-md-6"l><"col-sm-12 col-md-6"f>>' +
                    '<"row"<"col-sm-12"tr>>' +
                    '<"row"<"col-sm-12 col-md-5"i><"col-sm-12 col-md-7"p>>',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        text: '<i class="fa-solid fa-file-excel me-1"></i> Excel',
                        className: 'btn btn-success btn-sm',
                        title: tableTitle,
                        exportOptions: {
                            columns: ':visible:not(.no-export)',
                            orthogonal: 'export'
                        },
                        filename: function () {
                            return tableTitle.replace(/\s+/g, '_') + '_' + new Date().toISOString().slice(0, 10);
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        text: '<i class="fa-solid fa-file-pdf me-1"></i> PDF',
                        className: 'btn btn-danger btn-sm',
                        title: tableTitle,
                        exportOptions: {
                            columns: ':visible:not(.no-export)',
                            orthogonal: 'export'
                        },
                        filename: function () {
                            return tableTitle.replace(/\s+/g, '_') + '_' + new Date().toISOString().slice(0, 10);
                        },
                        customize: function (doc) {
                            // RTL support for PDF
                            if (doc.content && doc.content[1] && doc.content[1].table) {
                                doc.content[1].table.body.forEach(function (row) {
                                    row.forEach(function (cell) {
                                        cell.alignment = 'right';
                                    });
                                });
                            }
                            if (doc.defaultStyle) {
                                doc.defaultStyle.alignment = 'right';
                            }
                            if (doc.content && doc.content[0]) {
                                doc.content[0].alignment = 'center';
                            }
                        }
                    },
                    {
                        extend: 'print',
                        text: '<i class="fa-solid fa-print me-1"></i> طباعة',
                        className: 'btn btn-primary btn-sm',
                        title: tableTitle,
                        exportOptions: {
                            columns: ':visible:not(.no-export)',
                            orthogonal: 'export'
                        },
                        customize: function (win) {
                            $(win.document.body)
                                .css({
                                    "font-size": "12px",
                                    "direction": "rtl",
                                    "text-align": "right",
                                    "padding": "20px"
                                });

                            $(win.document.body)
                                .find("table")
                                .addClass("table table-bordered table-striped")
                                .css({
                                    "width": "100%",
                                    "border-collapse": "collapse"
                                });

                            $(win.document.body)
                                .find("h1")
                                .css({
                                    "text-align": "center",
                                    "margin-bottom": "20px",
                                    "font-size": "18px",
                                    "font-weight": "bold"
                                });

                            // Add print date
                            const now = new Date();
                            const dateStr = now.toLocaleDateString('ar-EG', {
                                year: 'numeric',
                                month: 'long',
                                day: 'numeric'
                            });
                            $(win.document.body).append(
                                '<p style="text-align:center;margin-top:20px;font-size:11px;color:#666;">' +
                                'تمت عملية الطباعة: ' + dateStr +
                                '</p>'
                            );
                        }
                    }
                ],
                initComplete: function () {
                    // Add custom styling after initialization
                    const api = this.api();

                    // Add search placeholder
                    $('.dataTables_filter input')
                        .attr('placeholder', 'بحث...')
                        .addClass('form-control form-control-sm');

                    // Style length menu
                    $('.dataTables_length select')
                        .addClass('form-select form-select-sm');

                    // Add export buttons container if needed
                    const buttonsContainer = $(api.table().container())
                        .find('.dt-buttons');
                    if (buttonsContainer.length) {
                        buttonsContainer.addClass('btn-group btn-group-sm');
                    }

                    // Handle RTL for DataTables controls
                    if (isRTL) {
                        $('.dataTables_filter').addClass('text-end');
                        $('.dataTables_length').addClass('text-end');
                    }
                },
                drawCallback: function () {
                    // Re-apply any custom styling after draw
                    const api = this.api();

                    // Add zebra striping for better readability
                    $(api.table().body()).find('tr').each(function (index) {
                        if (index % 2 === 0) {
                            $(this).addClass('table-row-even');
                        } else {
                            $(this).addClass('table-row-odd');
                        }
                    });
                }
            };

            // If no data, show empty message
            if (!hasData) {
                config.language.emptyTable = 'لا توجد بيانات لعرضها';
            }

            // Initialize DataTable
            const dataTable = $table.DataTable(config);

            // Store reference for later use
            $table.data('dataTable', dataTable);

            // Handle window resize for responsive
            let resizeTimer;
            $(window).on('resize', function () {
                clearTimeout(resizeTimer);
                resizeTimer = setTimeout(function () {
                    dataTable.responsive.rebuild();
                    dataTable.responsive.recalc();
                }, 250);
            });
        });

        console.log('📊 DataTables initialized successfully with Arabic support');
    });

    // ============================================================
    // HELPER FUNCTIONS - Exposed globally
    // ============================================================
    window.reloadDataTables = function () {
        $('.datatable').each(function () {
            const dt = $(this).data('dataTable');
            if (dt) {
                dt.ajax.reload(null, false);
            }
        });
    };

    window.refreshDataTablesResponsive = function () {
        $('.datatable').each(function () {
            const dt = $(this).data('dataTable');
            if (dt) {
                dt.responsive.rebuild();
                dt.responsive.recalc();
            }
        });
    };

    window.exportTableData = function (tableId, format) {
        const table = $('#' + tableId);
        const dt = table.data('dataTable');
        if (dt) {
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
        }
    };

    window.setDataTablePageLength = function (tableId, length) {
        const table = $('#' + tableId);
        const dt = table.data('dataTable');
        if (dt) {
            dt.page.len(length).draw();
        }
    };

    window.arabicLanguage = arabicLanguage;
} // End of jQuery safety check