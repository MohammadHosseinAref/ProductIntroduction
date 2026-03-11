var form = $("#myform")
form.submit(function (event) {
    event.preventDefault();
    $.ajax({
        url: $(this).attr("action"),
        type: $(this).attr("method"),
        datatype: "JSON",
        data: new FormData(this),
        processData: false,
        contentType: false,
        beforeSend: function () {
            fu_MyToast("success", "لطفا منتظر باشید");
        },
        complete: function () {
            // hide loading GIF
        },
        success: function (result) {
            if (result.status == 200 && result.message == true) {
                fu_MyToast("success", "ذخیره موفق آمیز بود");
                setTimeout(function () {
                    window.location.reload();
                }, 5000);
            } else {
                fu_MyToast("warning", result.message);
            }
        }
    })
})

function DeleteItem(id) {
    var result = confirm("آیا از حذف اطمینان دارید؟");
    if (result) {
        $.ajax({
            url: "/api/SubjectCategoriesApi/Delete/" + id,
            type: "DELETE",
            datatype: "JSON",
            processData: false,
            contentType: false,
            beforeSend: function () {
                fu_MyToast("success", "لطفا منتظر باشید");
            },
            complete: function () {
                // hide loading GIF
            },
            success: function (result) {
                if (result.status == 200 && result.message == true) {
                    window.location.reload();
                } else {
                    fu_MyToast("warning", result.message);
                }
            },
        })
    }
}
function Update(id) {
    var update = {
        ID_Sc:id,
        Name: $("#Name" + id).val(),
        Controller: $("#Controller" + id).val(),
        Action: $("#Action" + id).val(),
        Parametr1: $("#Parametr1" + id).val(),
        Parametr2: $("#Parametr2" + id).val(),
        Parametr3: $("#Parametr3" + id).val(),
        Parametr4: $("#Parametr4" + id).val(),
    }
    $.ajax({
        type: "put",
        contentType: "application/json; charset=utf-8",
        url: "/api/SubjectCategoriesApi/Update",
        data: JSON.stringify(update),
        beforeSend: function () {
            fu_MyToast("success", "لطفا منتظر باشید");
        },
        complete: function () {
        },
        success: function (result) {
            if (result.status == 200 && result.message == true) {
                fu_MyToast("success", "عملیات انجام شد");
            } else {
                console.log(result)
                fu_MyToast("warning", result.message);
            }
        },
    })
}

