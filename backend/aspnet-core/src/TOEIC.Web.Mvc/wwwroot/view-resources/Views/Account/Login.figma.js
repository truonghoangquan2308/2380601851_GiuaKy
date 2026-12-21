(function () {
  // Hiện/ẩn mật khẩu (Figma 01b).
  $("#TogglePassword").on("click", function () {
    var $p = $("#Password");
    $p.attr("type", $p.attr("type") === "password" ? "text" : "password");
  });
  // Tài khoản mẫu (Figma 01c): chỉ có ở môi trường Development, dùng tài khoản seed mặc định của ABP.
  $("#FillSample").on("click", function () {
    $(this).hide();
    $("#UserNameOrEmail").val("admin");
    $("#Password").val("123qwe");
  });
})();
