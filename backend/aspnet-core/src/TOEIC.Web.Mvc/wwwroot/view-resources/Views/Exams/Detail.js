(function () {
  var E = window.EXAM, cur = E.questions[0], editing = false, saved = false;
  var isDraft = E.status === "Draft";
  var PARTS = [{ n: 5, title: "Hoàn thành câu" }, { n: 6, title: "Hoàn thành đoạn văn" }, { n: 7, title: "Đọc hiểu" }];
  var CHEV = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="m6 9 6 6 6-6"/></svg>';
  var CHECK = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><path d="M20 6 9 17l-5-5"/></svg>';
  var esc = T.esc;

  function catalog() {
    var h = "";
    PARTS.forEach(function (p) {
      var qs = E.questions.filter(function (q) { return q.partNumber === p.n; });
      var open = cur.partNumber === p.n;
      h += '<div class="t-part' + (open ? " is-open" : "") + '" data-part="' + p.n + '"><button type="button" class="t-part__head"><span><b>Part ' + p.n + "</b><small>" + p.title + "</small></span><em>" + qs.length + " câu " + CHEV + '</em></button><div class="t-part__grid">';
      qs.forEach(function (q) { h += '<button type="button" class="t-qno' + (q.number === cur.number ? " is-active" : "") + '" data-n="' + q.number + '">' + (q.number < 10 ? "0" + q.number : q.number) + "</button>"; });
      h += "</div></div>";
    });
    $("#Catalog").html(h);
  }

  function group(q) { return q.groupNumber == null ? null : E.groups.filter(function (g) { return g.groupNumber === q.groupNumber; })[0]; }

  function passage(q) {
    var g = group(q); if (!g) return "";
    var docs = g.documents;
    if (q.partNumber === 6) return '<div class="t-passage"><div><small>Đoạn văn ' + String(g.groupNumber % 1000).padStart(2, "0") + " · Câu " + g.firstQuestion + "–" + g.lastQuestion + "</small><p>" + esc(docs[0] && docs[0].content) + "</p></div></div>";
    return '<div class="t-passage' + (docs.length > 1 ? " t-passage--2" : "") + '">' + docs.map(function (d, i) {
      return "<div><small>Tài liệu " + String(i + 1).padStart(2, "0") + (d.title ? " · " + esc(d.title) : "") + "</small><p>" + esc(d.content) + "</p></div>";
    }).join("") + "</div>";
  }

  function render() {
    var q = cur, g = group(q), h = "";
    var kind = q.partNumber === 5 ? "Câu hỏi độc lập" : q.partNumber === 6 ? "Đoạn văn chứa " + (g.lastQuestion - g.firstQuestion + 1) + " câu liên kết" : (g.documents.length > 1 ? "Bài đọc kết hợp nhiều tài liệu" : "Bài đọc");
    h += '<div class="t-qcard__top"><span>PART ' + q.partNumber + " / CÂU " + String(q.number).padStart(2, "0") + "</span><span>" + kind + "</span></div>";
    h += "<h2>" + (editing ? "Chỉnh sửa nội dung" : "Nội dung câu hỏi") + "</h2>" + passage(q);
    if (editing) h += '<textarea class="t-qtext" id="EText" maxlength="2000" rows="2" aria-label="Nội dung câu hỏi">' + esc(q.text) + "</textarea>";
    else h += '<p class="t-qtext">' + esc(q.text) + "</p>";
    h += '<span class="t-optlabel">Lựa chọn A / B / C / D</span>';
    q.options.forEach(function (o) {
      if (editing) {
        h += '<div class="t-opt' + (o.isCorrect ? " is-correct" : "") + '" data-code="' + o.code + '"><span class="t-opt__code">' + o.code + '</span><input type="text" maxlength="1000" value="' + esc(o.content).replace(/"/g, "&quot;") + '" aria-label="Lựa chọn ' + o.code + '">' +
          (o.isCorrect ? '<span class="t-opt__tag">Đã chọn làm đáp án đúng</span>' : '<button type="button" class="t-link t-pick">Chọn đáp án</button>') + "</div>";
      } else {
        h += '<div class="t-opt' + (o.isCorrect ? " is-correct" : "") + '"><span class="t-opt__code">' + o.code + "</span>" + esc(o.content) + (o.isCorrect ? '<span class="t-opt__tag">' + CHECK + " Đáp án đúng</span>" : "") + "</div>";
      }
    });
    h += '<div class="t-meta2"><div><b>Gợi ý</b>' + (editing ? '<textarea id="EHint" maxlength="2000" rows="2">' + esc(q.hint) + "</textarea>" : "<span>" + esc(q.hint || "—") + "</span>") + "</div><div><b>Tags</b><span>" + esc(q.tag) + "</span></div></div>";
    if (editing) h += '<div class="t-qfoot"><button type="button" class="t-btn t-btn--ghost" id="CancelEdit">Hủy thay đổi</button><button type="button" class="t-btn" id="SaveEdit">Lưu thay đổi</button></div>';
    else if (saved) h += '<div class="t-qfoot"><a class="t-btn t-btn--ghost" href="' + abp.appPath + 'Exams">Về quản lý đề thi</a></div>';
    else h += '<div class="t-qfoot"><button type="button" class="t-btn t-btn--ghost" id="EditOne"' + (isDraft ? "" : " disabled") + ">Chỉnh sửa</button></div>";
    $("#QCard").html(h);
    $("#EditToggle").prop("disabled", editing || !isDraft).toggleClass("is-disabled", editing || !isDraft);
  }

  function go(n) { cur = E.questions.filter(function (q) { return q.number === n; })[0]; if (editing) editing = false; catalog(); render(); }
  function startEdit() {
    if (!isDraft) { T.banner("Chỉ chỉnh sửa được đề ở trạng thái bản nháp.", "error"); return; }
    editing = true; render();
  }

  $("#Catalog").on("click", ".t-part__head", function () { $(this).closest(".t-part").toggleClass("is-open"); });
  $("#Catalog").on("click", ".t-qno", function () { go(+$(this).data("n")); });
  $("#EditToggle").on("click", startEdit);
  $("#QCard").on("click", "#EditOne", startEdit);
  $("#QCard").on("click", "#CancelEdit", function () { editing = false; render(); });
  $("#QCard").on("click", ".t-pick", function () {
    var code = $(this).closest(".t-opt").data("code");
    cur.options.forEach(function (o) { o.isCorrect = o.code === code; });
    // giữ nội dung đang gõ
    $("#QCard .t-opt").each(function () { var c = $(this).data("code"); cur.options.forEach(function (o) { if (o.code === c) o.content = $(this).find("input").val(); }, this); });
    cur.text = $("#EText").val(); cur.hint = $("#EHint").val(); render();
  });
  var backup = null;
  $("#QCard").on("click", "#SaveEdit", function () {
    var opts = {};
    $("#QCard .t-opt").each(function () { opts[$(this).data("code")] = $(this).find("input").val(); });
    var correct = (cur.options.filter(function (o) { return o.isCorrect; })[0] || {}).code;
    var $b = $(this).prop("disabled", true);
    T.api(window.UPD_URL, { questionId: cur.id, text: $("#EText").val(), hint: $("#EHint").val(), correctCode: correct, options: opts }).then(function () {
      cur.text = $("#EText").val(); cur.hint = $("#EHint").val();
      cur.options.forEach(function (o) { o.content = opts[o.code]; });
      editing = false; saved = true; T.banner("");
      $("#SavedChip,#SessionBtn").prop("hidden", false); $("#EditToggle").hide(); render();
    }, function (e) { T.banner(e.message, "error"); $b.prop("disabled", false); });
  });

  $("#ShuffleQ,#ShuffleA").on("change", function () {
    T.api(window.SHUF_URL, { examId: E.id, shuffleQuestions: $("#ShuffleQ").is(":checked"), shuffleAnswers: $("#ShuffleA").is(":checked") })
      .fail(function (e) { T.banner(e.message, "error"); });
  });
  $("#OpenSettings").on("click", function () { T.close($("#TSettings")); $(".t-toolbar").get(0).scrollIntoView({ behavior: "smooth" }); });

  catalog(); render();
  if (window.EXAM_EDIT) startEdit();
})();
