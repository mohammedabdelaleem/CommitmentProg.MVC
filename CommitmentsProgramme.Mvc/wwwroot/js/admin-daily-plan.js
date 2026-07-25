$(function () {

  let index = $("#commitmentsContainer .commitment-item").length;

  // ==========================
  // Add Commitment
  // ==========================

  $("#btnAddCommitment").on("click", function () {

    $.get("/Admin/DailyPlans/GetCommitmentRow",
      { index: index },
      function (html) {

        $("#commitmentsContainer").append(html);

        initializePlugins();

        index++;
      });

  });

  // ==========================
  // Remove Commitment
  // ==========================

  $(document).on("click", ".removeCommitment", function () {

    $(this)
      .closest(".commitment-item")
      .remove();

    reIndex();

  });

  // ==========================
  // Plugins
  // ==========================

  function initializePlugins() {

    $(".select2").select2({
      width: '100%'
    });

  }

  initializePlugins();

  // ==========================
  // ReIndex
  // ==========================

  function reIndex() {

    $("#commitmentsContainer .commitment-item").each(function (i) {

      $(this)
        .find("input,select,textarea")
        .each(function () {

          let name = $(this).attr("name");

          if (!name)
            return;

          name = name.replace(/Commitments\[\d+\]/g,
            `Commitments[${i}]`);

          $(this).attr("name", name);

        });

    });

    index = $("#commitmentsContainer .commitment-item").length;

  }

});


