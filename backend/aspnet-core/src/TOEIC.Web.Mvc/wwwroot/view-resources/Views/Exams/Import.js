(function () {
  var file = null;
  function kb(n) { return Math.max(1, Math.round(n / 1024)) + " KB"; }
  function step(n) { $(".t-step").each(function () { var s = +$(this).data("step"); $(this).toggleClass("is-active", s === n).toggleClass("is-done", s < n); $(this).find(".t-step__dot").html(s < n ? '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M20 6 9 17l-5-5"/></svg>' : s); }); }

  function setFile(f) {
    if (!f) return;
    if (!/\.docx$/i.test(f.name)) { T.banner("Chỉ hỗ trợ định dạng .docx.", "error"); return; }
    T.banner("");
    file = f;
    $("#FileName").text(f.name); $("#FileMeta").text(kb(f.size) + " · Tài liệu Word");
    $("#FileBar,#ClearBtn").prop("hidden", false);
    $("#CheckBtn").prop("disabled", false).removeClass("is-disabled");
  }
  function clear() { file = null; $("#FileInput").val(""); $("#FileBar,#ClearBtn").prop("hidden", true); $("#CheckBtn").prop("disabled", true).addClass("is-disabled"); step(1); }

  $("#PickBtn").on("click", function () { $("#FileInput").trigger("click"); });
  $("#FileInput").on("change", function () { setFile(this.files[0]); });
  $("#ClearBtn").on("click", clear);
  $("#Drop").on("dragover", function (e) { e.preventDefault(); $(this).addClass("is-over"); })
    .on("dragleave drop", function (e) { e.preventDefault(); $(this).removeClass("is-over"); if (e.type === "drop") setFile(e.originalEvent.dataTransfer.files[0]); });

  $("[data-sample]").on("click", function () {
    var name = $(this).data("sample");
    T.close($("#TSamples"));
    fetch(abp.appPath + "samples/" + name).then(function (r) { if (!r.ok) throw 0; return r.blob(); })
      .then(function (b) { setFile(new File([b], name, { type: b.type })); })
      .catch(function () { T.banner("Không tải được tệp mẫu.", "error"); });
  });

  $("#CheckBtn").on("click", function () {
    if (!file) return;
    var fd = new FormData(); fd.append("file", file);
    var $b = $(this).prop("disabled", true).text("Đang kiểm tra...");
    step(2);
    abp.ajax({ url: abp.appPath + "Exams/ImportFile", type: "POST", data: fd, processData: false, contentType: false, abpHandleError: false })
      .done(render)
      .fail(function (e) { step(1); T.banner((e && e.message) || "Không import được tệp. Vui lòng thử lại.", "error"); })
      .always(function () { $b.prop("disabled", false).text("Kiểm tra và Import"); });
  });

  function render(r) {
    $("#PaneUpload").prop("hidden", true); $("#PaneResult").prop("hidden", false);
    $("#RFileName").text(r.fileName); $("#RFileMeta").text(kb(r.fileSize) + " · Tài liệu Word");
    $("#RFileState").text(r.ok ? "Hợp lệ" : "Có lỗi").toggleClass("t-pill--success", r.ok).toggleClass("t-pill--error", !r.ok);
    var $b = $("#RBanner").removeClass("t-result--ok t-result--err");
    var icon = r.ok ? '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M20 6 9 17l-5-5"/></svg>' : '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M10.29 3.86 1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"/><path d="M12 9v4M12 17h.01"/></svg>';
    if (r.ok) {
      $b.addClass("t-result--ok").html(icon + "<div><b>Kiểm tra thành công</b><span>Đã import " + r.total + " câu hỏi vào đề thi ở trạng thái bản nháp.</span></div>");
      $("#RStats").prop("hidden", false); $("#RTotal").text(r.total); $("#RP5").text(r.part5); $("#RP6").text(r.part6); $("#RP7").text(r.part7);
      $("#RErrors").empty(); $("#AgainBtn").prop("hidden", true);
      $("#PreviewBtn").prop("hidden", false).attr("href", abp.appPath + "Exams/Detail/" + r.examId);
      step(3);
    } else {
      var n = r.errors.length;
      $b.addClass("t-result--err").html(icon + "<div><b>Import thất bại · " + n + " lỗi</b><span>Đã hủy toàn bộ quá trình import. Không có dữ liệu nào được lưu.</span></div>");
      $("#RStats").prop("hidden", true); $("#PreviewBtn").prop("hidden", true); $("#AgainBtn").prop("hidden", false);
      $("#RErrors").html(r.errors.map(function (e) { return "<div><b>" + (e.number ? "Câu " + e.number + " · Part " + e.part : "Tệp") + "</b><span>" + T.esc(e.message) + "</span></div>"; }).join(""));
      step(2);
    }
  }
  $("#AgainBtn").on("click", function () { $("#PaneResult").prop("hidden", true); $("#PaneUpload").prop("hidden", false); clear(); });
})();
