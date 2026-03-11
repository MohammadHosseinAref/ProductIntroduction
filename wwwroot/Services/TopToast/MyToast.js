function fu_MyToast(type, title) {
    var html =
        "<div class='mytoast' id='divMyToast'>" +
        "<span id = 'MyTextToast' ></span>" +
        "<img id='MyImgsuccessToast' style='display: none' src='/images/success-icon.png' />" +
        "<img id='MyImgwarningToast' src='/images/warning-icon.png' /> </div>";
    $("#ToastDiv").html(html);
    switch (type) {
        case "success":
            $("#divMyToast").css("background-color", "rgba(62, 180, 131, 0.86)");
            $("#MyImgsuccessToast").css("display", "");
            $("#MyImgwarningToast").css("display", "none");
            break;
        case "warning":
            $("#divMyToast").css("background-color", "rgb(227, 215, 69, 0.86)");
            $("#MyImgsuccessToast").css("display", "none");
            $("#MyImgwarningToast").css("display", "");
            break;
        default:
    }
    $("#MyTextToast").html(title);
    setTimeout(function () {
        $("#divMyToast").slideUp();
    }, 6000)
    setTimeout(function () {
        //$("#ToastDiv").html("");
    }, 10000)
}