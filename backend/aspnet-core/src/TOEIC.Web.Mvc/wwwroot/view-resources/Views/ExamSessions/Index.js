(function () {
  var $f = $("#SessForm"); if (!$f.length) return;
  var id = +$f.data("id"), status = $f.data("status");
  var draftLike = status === "Draft" || status === "Stopped"; var editable = draftLike;

  function fmt(v) { var d = new Date(v); var p = function (n) { return String(n).padStart(2, "0"); }; return p(d.getDate()) + "/" + p(d.getMonth() + 1) + "/" + d.getFullYear() + " · " + p(d.getHours()) + ":" + p(d.getMinutes()) + "–" + p(new Date($("#SEnd").val()).getHours()) + ":" + p(new Date($("#SEnd").val()).getMinutes()); }

  // Nút theo trạng thái (Figma 06 / 06a)
  $("#BtnSave").toggle(true).prop("disabled", !draftLike && id !== 0);
  $("#BtnActivate").toggle(draftLike);
  $("#BtnStop").toggle(status === "Active" || status === "Scheduled");
  $("#BtnStats").toggle(id > 0 && !draftLike);
  if (status === "Active") $("#BtnSave").addClass("is-disabled");
  if (!editable && id !== 0) $("#SessForm input,#SessForm select").prop("disabled", true);
  if (id === 0) $("#BtnStop").show().prop("disabled", true).addClass("is-disabled");
  if (id !== 0 && draftLike) $("#BtnStop").show().prop("disabled", true).addClass("is-disabled");

  $("#SExam").on("change", function () {
    var o = $(this).find(":selected");
    $("#SQ").val(o.data("q") + " câu"); $("#SDur").val(o.data("d")); $("#SDurText").text(o.data("d"));
    if (id === 0) $("#SName").val("Ca thi · " + String(o.data("title")).replace("TOEIC Reading · ", ""));
  });
  $("#SDur").on("input", function () { $("#SDurText").text($(this).val()); });

  function payload() {
    return { id: id || null, name: $("#SName").val(), examId: +$("#SExam").val() || 0, startAt: $("#SStart").val(), endAt: $("#SEnd").val(), durationMinutes: +$("#SDur").val() || 0 };
  }
  function valid() {
    var p = payload();
    if (!p.name.trim()) return "Tên ca thi không được để trống.";
    if (!p.examId) return "Hãy chọn một đề thi đã xuất bản.";
    if (!p.startAt || !p.endAt) return "Hãy nhập thời gian bắt đầu và kết thúc.";
    if (new Date(p.endAt) <= new Date(p.startAt)) return "Thời gian kết thúc phải sau thời gian bắt đầu.";
    if (p.durationMinutes <= 0) return "Thời gian làm bài phải lớn hơn 0.";
    return null;
  }
  function flash(msg, k) { T.flash(msg, k); }

  $("#BtnSave").on("click", function () {
    var err = valid(); if (err) return T.banner(err, "error");
    var $b = $(this).prop("disabled", true);
    T.api(window.SESS_URL.save, payload()).then(function (s) { flash("Đã lưu cấu hình ca thi ở trạng thái bản nháp."); location.href = window.SESS_URL.index + "?id=" + s.id; },
      function (e) { T.banner(e.message, "error"); $b.prop("disabled", false); });
  });

  $("#BtnActivate").on("click", function () {
    var err = valid(); if (err) return T.banner(err, "error");
    var p = payload(), o = $("#SExam :selected");
    T.confirm({
      eyebrow: "XÁC NHẬN  /  CA THI", title: "Kích hoạt ca thi?", text: "Ca thi sẽ mở theo khung giờ đã thiết lập. Mỗi lượt làm bài có thời lượng " + p.durationMinutes + " phút.",
      item: { title: p.name, meta: fmt(p.startAt) + " · " + o.data("q") + " câu", code: String(o.text()).replace(/^.*·\s*/, "") }, confirm: "Xác nhận kích hoạt",
      onConfirm: function () {
        return T.api(window.SESS_URL.save, p).then(function (s) { return T.api(window.SESS_URL.activate, { id: s.id }).then(function () { flash("Đã kích hoạt " + p.name + "."); location.href = window.SESS_URL.index + "?id=" + s.id; }); },
          function (e) { T.banner(e.message, "error"); });
      }
    });
  });

  $("#BtnStop").on("click", function () {
    var p = payload(), o = $("#SExam :selected");
    T.confirm({
      eyebrow: "XÁC NHẬN  /  CA THI", title: "Ngừng ca thi?", text: "Ca thi sẽ đóng ngay. Sinh viên không thể bắt đầu thêm lượt làm bài mới.",
      item: { title: p.name, meta: fmt(p.startAt) + " · " + o.data("q") + " câu" }, confirm: "Xác nhận ngừng ca", danger: true,
      onConfirm: function () { return T.api(window.SESS_URL.stop, { id: id }).then(function () { flash("Đã ngừng " + p.name + ".", "warn"); location.href = window.SESS_URL.index + "?id=" + id; }, function (e) { T.banner(e.message, "error"); }); }
    });
  });

})();
