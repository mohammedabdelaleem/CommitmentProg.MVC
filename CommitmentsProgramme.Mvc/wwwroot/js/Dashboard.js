$(function () {

  $("#SearchType").change(function () {

    if ($(this).val() === "DutySchedule") {

      $("#officerSearchDiv").removeClass("d-none");

    }
    else {

      $("#officerSearchDiv").addClass("d-none");

    }

  });

  $("#smartSearchForm").submit(function (e) {

    e.preventDefault();

    $.ajax({

      url: "/Admin/Home/Search",

      method: "POST",

      data: $(this).serialize(),

      success: function (html) {

        $("#searchResults").html(html);

      }

    });

  });

});

$(document).on("click", ".completeAlert", function () {

  let btn = $(this);

  $.post("/Home/CompleteAlert",

    {

      id: btn.data("id")

    },

    function () {

      btn.closest("tr").fadeOut();

    });

});
