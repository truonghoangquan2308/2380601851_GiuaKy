(function () {
  $("#ReturnUrlHash").val(location.hash);

  var _$form = $("#LoginForm");

  _$form.submit(function (e) {
    e.preventDefault();

    if (!_$form.valid()) {
      return;
    }

    // Lỗi hiển thị ngay trên biểu mẫu theo Figma 01a (thay cho hộp thoại mặc định của ABP).
    $("#LoginError").removeClass("is-visible");
    $(".t-input").removeClass("is-error");
    abp.ui.setBusy(
      $("body"),

      abp.ajax({
        contentType: "application/x-www-form-urlencoded",
        url: _$form.attr("action"),
        data: _$form.serialize(),
        abpHandleError: false,
      }).fail(function () {
        $("#LoginError")
          .html('<svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="vertical-align:-2px;margin-right:8px"><path d="M10.29 3.86 1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"/><path d="M12 9v4M12 17h.01"/></svg>Email hoặc mật khẩu không đúng. Vui lòng thử lại.')
          .addClass("is-visible");
        $(".t-input").addClass("is-error");
      }),
    );
  });
})();
