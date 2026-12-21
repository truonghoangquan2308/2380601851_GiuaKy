/* Tiện ích dùng chung cho giao diện giảng viên TOEIC Reading. */
window.T = (function () {
  var T = {};

  // Gọi action MVC (ABP bọc kết quả {success,result,error}). Trả về jQuery promise; lỗi => err.message.
  T.api = function (url, data, opts) {
    var d = $.Deferred();
    abp.ajax($.extend({ url: url, type: "POST", data: data === undefined ? undefined : JSON.stringify(data), abpHandleError: false }, opts || {}))
      .done(function (r) { d.resolve(r); })
      .fail(function (e) { d.reject({ message: (e && e.message) || (e && e.responseJSON && e.responseJSON.error && e.responseJSON.error.message) || "Không thực hiện được. Vui lòng thử lại." }); });
    return d.promise();
  };

  T.flash = function (msg, kind) { sessionStorage.setItem("tFlash", JSON.stringify({ m: msg, k: kind })); };
  $(function () { var f = sessionStorage.getItem("tFlash"); if (f) { sessionStorage.removeItem("tFlash"); try { f = JSON.parse(f); T.banner(f.m, f.k); } catch (e) { T.banner(f); } } });

  T.esc = function (s) { return $("<div>").text(s == null ? "" : s).html(); };

  T.banner = function (msg, kind) {
    var $b = $("#TBanner");
    $b.removeClass("t-banner--error t-banner--info is-visible");
    if (!msg) return;
    if (kind === "error") $b.addClass("t-banner--error");
    if (kind === "info") $b.addClass("t-banner--info");
    if (kind === "warn") $b.addClass("t-banner--warn");
    $b.text(msg).addClass("is-visible");
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  // Hộp thoại xác nhận theo Figma. opts: {eyebrow,title,text,item:{title,meta,code},confirm,danger,onConfirm}
  T.confirm = function (o) {
    var $m = $("#TConfirm");
    $m.find(".t-modal__eyebrow").text(o.eyebrow || "");
    $m.find("h3").text(o.title);
    $m.find(".t-modal__text").text(o.text || "");
    var $it = $m.find(".t-modal__item").toggle(!!o.item);
    if (o.item) { $it.find("b").text(o.item.title); $it.find("small").text(o.item.meta || ""); $it.find("em").text(o.item.code || ""); }
    var $ok = $m.find("[data-ok]").text(o.confirm).toggleClass("t-btn--danger", !!o.danger).prop("disabled", false);
    $ok.off("click").on("click", function () {
      $ok.prop("disabled", true);
      Promise.resolve(o.onConfirm && o.onConfirm()).finally(function () { T.close($m); });
    });
    $m.addClass("is-open");
  };
  T.close = function ($m) { $m.removeClass("is-open"); };
  T.open = function (sel) { $(sel).addClass("is-open"); };

  // Biểu đồ SVG đơn giản
  T.line = function (el, labels, values) {
    var W = 648, H = 150, L = 28, B = 22, T0 = 6, max = Math.max(300, Math.ceil(Math.max.apply(null, values.concat([1])) / 100) * 100);
    var pw = W - L - 6, ph = H - B - T0, n = values.length;
    var x = function (i) { return L + (n === 1 ? pw / 2 : i * pw / (n - 1)); }, y = function (v) { return T0 + ph - v / max * ph; };
    var g = "";
    for (var k = 0; k <= 3; k++) { var gy = T0 + ph * k / 3; g += '<line x1="' + L + '" x2="' + (W - 6) + '" y1="' + gy + '" y2="' + gy + '" stroke="#e1e8f3" stroke-dasharray="3 3"/><text x="0" y="' + (gy + 4) + '" font-size="10" fill="#52627c">' + Math.round(max - max * k / 3) + '</text>'; }
    var pts = values.map(function (v, i) { return [x(i), y(v)]; }), d = "";
    pts.forEach(function (p, i) {
      if (i === 0) d = "M" + p[0] + " " + p[1];
      else { var q = pts[i - 1], cx = (q[0] + p[0]) / 2; d += " C" + cx + " " + q[1] + " " + cx + " " + p[1] + " " + p[0] + " " + p[1]; }
    });
    var area = d + " L" + pts[n - 1][0] + " " + (T0 + ph) + " L" + pts[0][0] + " " + (T0 + ph) + " Z";
    var s = '<svg class="t-svgchart" viewBox="0 0 ' + W + " " + H + '" preserveAspectRatio="none"><defs><linearGradient id="tg" x1="0" x2="0" y1="0" y2="1"><stop offset="0" stop-color="#2456db" stop-opacity=".18"/><stop offset="1" stop-color="#2456db" stop-opacity="0"/></linearGradient></defs>' + g;
    s += '<path d="' + area + '" fill="url(#tg)"/><path d="' + d + '" fill="none" stroke="#2456db" stroke-width="2"/>';
    pts.forEach(function (p, i) { s += '<circle cx="' + p[0] + '" cy="' + p[1] + '" r="3" fill="#fff" stroke="#2456db" stroke-width="1.5"/><text x="' + p[0] + '" y="' + (H - 6) + '" font-size="10" fill="#52627c" text-anchor="' + (i === 0 ? 'start' : i === n - 1 ? 'end' : 'middle') + '">' + T.esc(labels[i]) + "</text>"; });
    $(el).html(s + "</svg>");
  };
  T.bars = function (el, labels, values) {
    var W = 396, H = 150, B = 20, ph = H - B - 4, max = Math.max.apply(null, values.concat([1])), top = values.indexOf(max), bw = 38, gap = W / values.length;
    var s = '<svg class="t-svgchart" viewBox="0 0 ' + W + " " + H + '" preserveAspectRatio="none">';
    for (var k = 0; k < 4; k++) { var gy = 4 + ph * k / 3; s += '<line x1="0" x2="' + W + '" y1="' + gy + '" y2="' + gy + '" stroke="#e1e8f3" stroke-dasharray="3 3"/>'; }
    values.forEach(function (v, i) {
      var h = v / max * ph, cx = gap * i + gap / 2;
      s += '<rect x="' + (cx - bw / 2) + '" y="' + (4 + ph - h) + '" width="' + bw + '" height="' + h + '" rx="4" fill="' + (i === top && v > 0 ? "#2456db" : "#8fb0f9") + '"/><text x="' + cx + '" y="' + (H - 5) + '" font-size="9" fill="#52627c" text-anchor="' + (i === 0 ? 'start' : i === values.length - 1 ? 'end' : 'middle') + '">' + T.esc(labels[i]) + "</text>";
    });
    $(el).html(s + "</svg>");
  };
  T.donut = function (el, pct) {
    var r = 42, c = 2 * Math.PI * r, o = c * (1 - pct / 100);
    $(el).html('<svg width="110" height="110" viewBox="0 0 110 110"><circle cx="55" cy="55" r="' + r + '" fill="none" stroke="#e1e8f3" stroke-width="9"/><circle cx="55" cy="55" r="' + r + '" fill="none" stroke="#2456db" stroke-width="9" stroke-linecap="round" stroke-dasharray="' + c + '" stroke-dashoffset="' + o + '" transform="rotate(-90 55 55)"/></svg><b>' + String(pct).replace(".", ",") + "%</b>");
  };

  $(document).on("click", ".t-modal [data-close]", function () { T.close($(this).closest(".t-modal")); });
  $(document).on("click", ".t-modal", function (e) { if (e.target === this) T.close($(this)); });
  $(document).on("keydown", function (e) { if (e.key === "Escape") $(".t-modal.is-open").removeClass("is-open"); });
  $(document).on("click", ".t-menu__btn", function (e) { e.stopPropagation(); var $m = $(this).closest(".t-menu"); $(".t-menu").not($m).removeClass("is-open"); $m.toggleClass("is-open"); });
  $(document).on("click", function () { $(".t-menu").removeClass("is-open"); });

  // Thông báo (chuông)
  $(document).on("click", "#TBell", function () {
    var $b = $("#TNotifyBody").html('<p style="color:#52627c;font-size:13px">Đang tải...</p>');
    T.open("#TNotify");
    $.get(abp.appPath + "Home/Notifications").done(function (r) {
      r = r.result || r; var h = "";
      (r.items || []).forEach(function (i) { h += '<a class="t-modal__item" style="text-decoration:none" href="' + T.esc(i.url) + '"><span><b>' + T.esc(i.title) + "</b><small>" + T.esc(i.meta) + "</small></span><em>" + T.esc(i.action) + " →</em></a>"; });
      $b.html(h || '<p style="color:#52627c;font-size:13px">Chưa có cập nhật nào.</p>');
    }).fail(function () { $b.html('<p style="color:#b42336;font-size:13px">Không tải được thông báo.</p>'); });
  });
  return T;
})();
