//======================================================
// Helper: Convert numbers to Arabic
//======================================================

function toArabicNumber(num) {
  const arabicDigits = '٠١٢٣٤٥٦٧٨٩';
  return num.toString().replace(/\d/g, d => arabicDigits[parseInt(d)]);
}

//======================================================
// Helper: Convert month number to Arabic month name
//======================================================

function getArabicMonthName(monthIndex) {
  const monthNames = [
    'يناير', 'فبراير', 'مارس', 'أبريل', 'مايو', 'يونيو',
    'يوليو', 'أغسطس', 'سبتمبر', 'أكتوبر', 'نوفمبر', 'ديسمبر'
  ];
  return monthNames[monthIndex];
}

//======================================================
// Load Calendar Partial
//======================================================

function loadMiniCalendar(month = null, year = null) {
  if (typeof jQuery === 'undefined' || !jQuery) {
    console.warn('jQuery not loaded, retrying...');
    setTimeout(function () {
      loadMiniCalendar(month, year);
    }, 100);
    return;
  }

  var $ = jQuery;
  var url = "/Calendar/Mini";

  if (month && year) {
    url += `?month=${month}&year=${year}`;
  }

  $("#calendarContainer").load(url, function (response, status, xhr) {
    if (status === "error") {
      console.error("Failed to load calendar:", xhr.status, xhr.statusText);
    }
  });
}

//======================================================
// Apply Arabic numbers to month/year selectors
//======================================================

function applyArabicNumbersToSelectors() {
  if (typeof jQuery === 'undefined' || !jQuery) return;

  var $ = jQuery;

  // Update month selector text
  $('#monthSelector option').each(function () {
    var val = $(this).val();
    if (val) {
      var monthIndex = parseInt(val) - 1;
      var monthName = getArabicMonthName(monthIndex);
      $(this).text(monthName);
    }
  });

  // Update year selector text
  $('#yearSelector option').each(function () {
    var val = $(this).val();
    if (val) {
      $(this).text(toArabicNumber(val));
    }
  });

  // Update selected values display
  var currentMonth = $('#monthSelector').val();
  var currentYear = $('#yearSelector').val();
  if (currentMonth) {
    var monthIndex = parseInt(currentMonth) - 1;
    $('#monthSelector option:selected').text(getArabicMonthName(monthIndex));
  }
  if (currentYear) {
    $('#yearSelector option:selected').text(toArabicNumber(currentYear));
  }
}

//======================================================
// Initialize Calendar
//======================================================

function initializeMiniCalendar(month, year) {
  if (typeof jQuery === 'undefined' || !jQuery) {
    console.warn('jQuery not loaded, cannot initialize calendar');
    return;
  }

  var $ = jQuery;

  if (window.miniCalendar) {
    window.miniCalendar.destroy();
    window.miniCalendar = null;
  }

  var calendarEl = document.getElementById("calendar");
  if (!calendarEl) {
    console.warn("Calendar element not found!");
    return;
  }

  //--------------------------------------------------
  // Initial Date
  //--------------------------------------------------
  var storedDate = sessionStorage.getItem("selectedDate");

  if (!storedDate) {
    storedDate = year + '-' + month.toString().padStart(2, "0") + '-01';
  }

  window.currentMonth = month;
  window.currentYear = year;

  //--------------------------------------------------
  // Custom Day Cell Content - Display Arabic numbers
  //--------------------------------------------------
  function dayCellContent(info) {
    var dayNumber = info.dayNumberText;
    return toArabicNumber(dayNumber);
  }

  //--------------------------------------------------
  // Calendar
  //--------------------------------------------------
  window.miniCalendar = new FullCalendar.Calendar(calendarEl, {
    locale: "ar",
    direction: "rtl",
    initialView: "dayGridMonth",
    initialDate: storedDate,
    headerToolbar: false,
    fixedWeekCount: false,
    dayMaxEvents: false,
    selectable: false,
    editable: false,

    // Custom day cell content for Arabic numbers
    dayCellContent: dayCellContent,

    //--------------------------------------------------
    // Month Changed
    //--------------------------------------------------
    datesSet: function (info) {
      var current = info.view.currentStart;
      window.currentMonth = current.getMonth() + 1;
      window.currentYear = current.getFullYear();

      // Update selectors with Arabic numbers
      var monthSelector = $("#monthSelector");
      var yearSelector = $("#yearSelector");

      // Update month selector value and display
      monthSelector.val(window.currentMonth);
      var monthIndex = window.currentMonth - 1;
      monthSelector.find('option:selected').text(getArabicMonthName(monthIndex));

      // Update year selector value and display
      yearSelector.val(window.currentYear);
      yearSelector.find('option:selected').text(toArabicNumber(window.currentYear));

      // Refetch events
      if (window.miniCalendar) {
        window.miniCalendar.refetchEvents();
      }
    },

    //--------------------------------------------------
    // Click Day
    //--------------------------------------------------
    dateClick: function (info) {
      sessionStorage.setItem("selectedDate", info.dateStr);
      window.location = "/DailyPlan/Details?date=" + info.dateStr;
    },

    //--------------------------------------------------
    // Events
    //--------------------------------------------------
    events: function (info, successCallback, failureCallback) {
      $.ajax({
        url: "/Calendar/Events",
        type: "GET",
        data: {
          month: window.currentMonth,
          year: window.currentYear
        },
        success: function (events) {
          successCallback(events);

          requestAnimationFrame(function () {
            //--------------------------------------------------
            // Daily Plans - Add has-plan class
            //--------------------------------------------------
            events.forEach(function (e) {
              var dayEl = document.querySelector('[data-date="' + e.start + '"]');
              if (dayEl) {
                var frame = dayEl.querySelector('.fc-daygrid-day-frame');
                if (frame) {
                  frame.classList.add('has-plan');
                }
              }
            });

            //--------------------------------------------------
            // Selected Day - Add selected-day class
            //--------------------------------------------------
            var selected = sessionStorage.getItem("selectedDate");
            if (selected) {
              // Remove previous selected-day
              document.querySelectorAll('.fc-daygrid-day-frame.selected-day')
                .forEach(function (el) {
                  el.classList.remove('selected-day');
                });

              var dayEl = document.querySelector('[data-date="' + selected + '"]');
              if (dayEl) {
                var frame = dayEl.querySelector('.fc-daygrid-day-frame');
                if (frame) {
                  frame.classList.add('selected-day');
                }
              }
            }

            // Apply Arabic numbers to day cells (re-run after events)
            document.querySelectorAll('.fc-daygrid-day-number').forEach(function (el) {
              var text = el.textContent.trim();
              if (text && !isNaN(text)) {
                el.textContent = toArabicNumber(text);
              }
            });
          });
        },
        error: function (xhr, status, error) {
          console.error("Failed to fetch events:", error);
          failureCallback([]);
        }
      });
    },

    //--------------------------------------------------
    // Existing Daily Plan
    //--------------------------------------------------
    eventClick: function (info) {
      info.jsEvent.preventDefault();
      window.location = "/DailyPlan/Create/" + info.event.id;
    },

    //--------------------------------------------------
    // After render - Apply Arabic numbers
    //--------------------------------------------------
    viewDidMount: function () {
      applyArabicNumbersToAllDayCells();
    }
  });

  //--------------------------------------------------
  // Helper: Apply Arabic numbers to all day cells
  //--------------------------------------------------
  function applyArabicNumbersToAllDayCells() {
    document.querySelectorAll('.fc-daygrid-day-number').forEach(function (el) {
      var text = el.textContent.trim();
      if (text && !isNaN(text)) {
        el.textContent = toArabicNumber(text);
      }
    });
  }

  //--------------------------------------------------
  // Render
  //--------------------------------------------------
  window.miniCalendar.render();

  // Apply Arabic numbers after render
  setTimeout(function () {
    applyArabicNumbersToAllDayCells();
    applyArabicNumbersToSelectors();
  }, 50);

  syncSelectors();

  //--------------------------------------------------
  // Month / Year Selector
  //--------------------------------------------------
  $("#monthSelector, #yearSelector")
    .off("change")
    .on("change", function () {
      var month = parseInt($("#monthSelector").val());
      var year = parseInt($("#yearSelector").val());

      // Update display with Arabic numbers
      var monthIndex = month - 1;
      $("#monthSelector option:selected").text(getArabicMonthName(monthIndex));
      $("#yearSelector option:selected").text(toArabicNumber(year));

      sessionStorage.removeItem("selectedDate");

      if (window.miniCalendar) {
        window.miniCalendar.gotoDate(new Date(year, month - 1, 1));
        syncSelectors();
      }
    });

  //--------------------------------------------------
  // Today
  //--------------------------------------------------
  $("#btnToday")
    .off("click")
    .on("click", function () {
      var today = new Date().toISOString().split("T")[0];
      sessionStorage.setItem("selectedDate", today);

      if (window.miniCalendar) {
        window.miniCalendar.gotoDate(today);
        syncSelectors();
      }
    });

  //--------------------------------------------------
  // Previous
  //--------------------------------------------------
  $("#btnPrev")
    .off("click")
    .on("click", function () {
      sessionStorage.removeItem("selectedDate");
      if (window.miniCalendar) {
        window.miniCalendar.prev();
        syncSelectors();
      }
    });

  //--------------------------------------------------
  // Next
  //--------------------------------------------------
  $("#btnNext")
    .off("click")
    .on("click", function () {
      sessionStorage.removeItem("selectedDate");
      if (window.miniCalendar) {
        window.miniCalendar.next();
        syncSelectors();
      }
    });

  //--------------------------------------------------
  // Synchronize
  //--------------------------------------------------
  function syncSelectors() {
    if (!window.miniCalendar) return;

    var current = window.miniCalendar.getDate();
    var month = current.getMonth() + 1;
    var year = current.getFullYear();

    // Update month selector
    $("#monthSelector").val(month);
    var monthIndex = month - 1;
    $("#monthSelector option:selected").text(getArabicMonthName(monthIndex));

    // Update year selector
    $("#yearSelector").val(year);
    $("#yearSelector option:selected").text(toArabicNumber(year));

    window.currentMonth = month;
    window.currentYear = year;

    if (window.miniCalendar) {
      window.miniCalendar.refetchEvents();
    }

    // Re-apply Arabic numbers to day cells
    setTimeout(function () {
      applyArabicNumbersToAllDayCells();
    }, 100);
  }

  //--------------------------------------------------
  // Handle window resize
  //--------------------------------------------------
  var resizeTimer;
  $(window).off("resize.calendar").on("resize.calendar", function () {
    clearTimeout(resizeTimer);
    resizeTimer = setTimeout(function () {
      if (window.miniCalendar) {
        window.miniCalendar.updateSize();
      }
    }, 250);
  });

  // console.log("📅 Mini calendar initialized with Arabic numbers for", month + "/" + year);
}

//======================================================
// Helper: Refresh Calendar
//======================================================

function refreshMiniCalendar() {
  if (window.miniCalendar) {
    window.miniCalendar.refetchEvents();

    // Re-apply selected day styling
    var selected = sessionStorage.getItem("selectedDate");
    if (selected) {
      document.querySelectorAll('.fc-daygrid-day-frame.selected-day')
        .forEach(function (el) {
          el.classList.remove('selected-day');
        });

      var dayEl = document.querySelector('[data-date="' + selected + '"]');
      if (dayEl) {
        var frame = dayEl.querySelector('.fc-daygrid-day-frame');
        if (frame) {
          frame.classList.add('selected-day');
        }
      }
    }

    // Re-apply Arabic numbers
    setTimeout(function () {
      document.querySelectorAll('.fc-daygrid-day-number').forEach(function (el) {
        var text = el.textContent.trim();
        if (text && !isNaN(text)) {
          el.textContent = toArabicNumber(text);
        }
      });
    }, 100);

    // console.log("🔄 Calendar refreshed");
  }
}

//======================================================
// Helper: Go to specific date
//======================================================

function goToDateInCalendar(dateStr) {
  if (window.miniCalendar) {
    sessionStorage.setItem("selectedDate", dateStr);
    window.miniCalendar.gotoDate(dateStr);
    syncSelectors();

    setTimeout(function () {
      refreshMiniCalendar();
    }, 100);

    // console.log("📅 Navigated to:", dateStr);
  }
}

//======================================================
// Helper: Get selected date
//======================================================

function getSelectedDate() {
  return sessionStorage.getItem("selectedDate") || null;
}

//======================================================
// Helper: Clear selected date
//======================================================

function clearSelectedDate() {
  sessionStorage.removeItem("selectedDate");
  if (window.miniCalendar) {
    refreshMiniCalendar();
  }
}

//======================================================
// EXPOSE GLOBALLY
//======================================================

window.loadMiniCalendar = loadMiniCalendar;
window.initializeMiniCalendar = initializeMiniCalendar;
window.refreshMiniCalendar = refreshMiniCalendar;
window.goToDateInCalendar = goToDateInCalendar;
window.getSelectedDate = getSelectedDate;
window.clearSelectedDate = clearSelectedDate;
window.toArabicNumber = toArabicNumber;
window.getArabicMonthName = getArabicMonthName;
window.applyArabicNumbersToSelectors = applyArabicNumbersToSelectors;