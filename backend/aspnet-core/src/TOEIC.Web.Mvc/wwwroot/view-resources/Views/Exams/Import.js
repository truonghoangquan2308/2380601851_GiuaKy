(function () {
  var file = null;
  var previewToken = null;
  var previewResult = null;
  var previewPage = 0;
  var previewPageSize = 10;
  function kb(n) { return Math.max(1, Math.round(n / 1024)) + " KB"; }
  function step(n) { $(".t-step").each(function () { var s = +$(this).data("step"); $(this).toggleClass("is-active", s === n).toggleClass("is-done", s < n); $(this).find(".t-step__dot").html(s < n ? '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M20 6 9 17l-5-5"/></svg>' : s); }); }

  function setFile(f) {
    if (!f) return;
    if (!/\.docx$/i.test(f.name)) { T.banner("Chỉ hỗ trợ định dạng .docx.", "error"); return; }
    if (f.size > 100 * 1024 * 1024) { T.banner("Tệp DOCX vượt quá giới hạn 100 MB.", "error"); return; }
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
      .always(function () { $b.prop("disabled", false).text("Kiểm tra và xem trước"); });
  });

  function render(r) {
    previewResult = r;
    previewToken = r.previewToken || null;
    $("#PaneUpload").prop("hidden", true); $("#PaneResult").prop("hidden", false);
    $("#RFileName").text(r.fileName); $("#RFileMeta").text(kb(r.fileSize) + " · Tài liệu Word");
    $("#RFileState").text(r.ok ? "Hợp lệ" : "Có lỗi").toggleClass("t-pill--success", r.ok).toggleClass("t-pill--error", !r.ok);
    var $b = $("#RBanner").removeClass("t-result--ok t-result--err");
    var icon = r.ok ? '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M20 6 9 17l-5-5"/></svg>' : '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M10.29 3.86 1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"/><path d="M12 9v4M12 17h.01"/></svg>';
    if (r.ok) {
      $b.addClass("t-result--ok").html(icon + "<div><b>Trích xuất thành công</b><span>Đã trích xuất " + r.total + " câu hỏi. Kiểm tra xem trước trước khi lưu đề.</span></div>");
      $("#RStats").prop("hidden", false); $("#RTotal").text(r.total); $("#RP5").text(r.part5); $("#RP6").text(r.part6); $("#RP7").text(r.part7);
      $("#RErrors").empty(); $("#AgainBtn").prop("hidden", true);
      $("#PreviewBtn,#ConfirmBtn").prop("hidden", false);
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

  function renderPreviewPage() {
    if (!previewResult || !previewResult.preview) return;
    var p = previewResult.preview;
    var questions = p.questions || [];
    var pageCount = Math.max(1, Math.ceil(questions.length / previewPageSize));
    previewPage = Math.min(Math.max(previewPage, 0), pageCount - 1);
    var start = previewPage * previewPageSize;
    var pageQuestions = questions.slice(start, start + previewPageSize);
    var firstQuestion = pageQuestions.length ? pageQuestions[0].number : 0;
    var lastQuestion = pageQuestions.length ? pageQuestions[pageQuestions.length - 1].number : 0;
    var html = "";
    html += "<div style='display:flex;align-items:center;justify-content:space-between;gap:8px;margin:12px 0'><button type='button' class='t-btn t-btn--ghost' id='PreviewPrev'" + (previewPage === 0 ? " disabled" : "") + ">Trước</button><span>Câu " + (start + 1) + "–" + Math.min(start + pageQuestions.length, questions.length) + " / " + questions.length + " · Trang " + (previewPage + 1) + " / " + pageCount + "</span><button type='button' class='t-btn t-btn--ghost' id='PreviewNext'" + (previewPage >= pageCount - 1 ? " disabled" : "") + ">Sau</button></div>";
    (p.groups || []).filter(function (g) { return g.firstQuestion <= lastQuestion && g.lastQuestion >= firstQuestion; }).forEach(function (g) {
      var previewPart = g.groupNumber >= 7000 ? 7 : g.groupNumber >= 6000 ? 6 : 5;
      html += "<div style='margin:12px 0;padding:10px;border:1px solid #dde4ef;border-radius:10px'><b>Part " + previewPart + " · Câu " + g.firstQuestion + "–" + g.lastQuestion + "</b>";
      (g.documents || []).forEach(function (d) { html += "<p style='white-space:pre-wrap'>" + T.esc(d.title ? d.title + "\n" : "") + T.esc(d.content || "") + "</p>"; });
      html += "</div>";
    });
    pageQuestions.forEach(function (q) {
      html += "<div style='margin:12px 0;padding:10px;border:1px solid #dde4ef;border-radius:10px'><b>Part " + q.partNumber + " · Câu " + q.number + "</b><p>" + T.esc(q.text || "") + "</p>";
      (q.options || []).forEach(function (o) { html += "<div>" + o.code + ". " + T.esc(o.content || "") + (o.isCorrect ? " <b>[đáp án demo]</b>" : "") + "</div>"; });
      html += q.hint ? "<p><b>Gợi ý:</b> " + T.esc(q.hint) + "</p>" : "";
      html += "</div>";
    });
    $("#PreviewContent").html(html);
    $("#PreviewPrev").on("click", function () { previewPage--; renderPreviewPage(); });
    $("#PreviewNext").on("click", function () { previewPage++; renderPreviewPage(); });
  }

  function openPreview() {
    if (!previewResult || !previewResult.preview) return;
    var p = previewResult.preview;
    $("#PreviewTitle").text(p.title || previewResult.fileName);
    $("#PreviewMeta").text((p.totalQuestions || previewResult.total) + " câu · Part 5: " + previewResult.part5 + " · Part 6: " + previewResult.part6 + " · Part 7: " + previewResult.part7);
    previewPage = 0;
    renderPreviewPage();
    T.open("#TImportPreview");
  }

  function confirmImport() {
    if (!previewToken) return;
    var $b = $("#ConfirmBtn,#PreviewConfirmBtn").prop("disabled", true);
    T.api(abp.appPath + "Exams/ConfirmImport", { previewToken: previewToken, fileName: file ? file.name : (previewResult ? previewResult.fileName : "") })
      .then(function (r) {
        if (!r.ok) { T.banner(r.errors.map(function (e) { return e.message; }).join(" "), "error"); return; }
        T.close($("#TImportPreview"));
        T.flash("Đã lưu đề " + r.examCode + " ở trạng thái bản nháp.", null);
        location.href = abp.appPath + "Exams/Detail/" + r.examId;
      }, function (e) { T.banner(e.message, "error"); })
      .always(function () { $b.prop("disabled", false); });
  }

  $("#PreviewBtn").on("click", openPreview);
  $("#ConfirmBtn,#PreviewConfirmBtn").on("click", confirmImport);
})();
