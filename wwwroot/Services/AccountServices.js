function sendDatta() {
    var emailInput = $("#register-email").val();
    var passInput = $("#login-password").val();
    var Usermodel = { 'Email_username': emailInput, 'Pass': passInput };
    var myUrl = "/api/AccountApi/Login";
    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: myUrl,
        data: JSON.stringify(Usermodel ),
        datatype: "json",
        beforeSend: function () {
            fu_MyToast("success", "لطفا منتظر باشید");
        },
        complete: function () {
            // hide loading GIF
        },
        success: function (result) {
            if (result.status == 200 && result.message == true) {
                fu_MyToast("success", "خوش آمدین");
                window.location.href ="/Management/Main"
            }
        },
        error: function (xmlhttprequest, textstatus, errorthrown) {
            
        }
    });//end of $.ajax()
}