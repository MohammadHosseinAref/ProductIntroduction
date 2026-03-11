var form = $("#formGrous")
form.submit(function (event) {
    event.preventDefault();
    setName("Groups");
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
                }, 2000);
            } else {
                fu_MyToast("warning", result.message);
            }
        }
    })
})
$("#formCategory").submit(function (event) {
    event.preventDefault();
    setName("Category");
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
                }, 2000);
            } else {
                fu_MyToast("warning", result.message);
            }
        }
    })
})
$("#formSubCategogy").submit(function (event) {
    event.preventDefault();
    setName("SubCategogy");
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
                }, 2000);
            } else {
                fu_MyToast("warning", result.message);
            }
        }
    })
})
function setName(type) {
    var lan = $("#AllLangues").val().split('/');
    var name = "";
    for (var i = 0; i < lan.length - 1; i++) {
        name += $("#Name" + type + lan[i]).val() + "/";
    }
    $("#setName" + type).val(name.substring(0, name.length - 1));
}

function DeleteItem(id) {
    var result = confirm("آیا از حذف اطمینان دارید؟");
    if (result) {
        $.ajax({
            url: "/api/MenueApi/Delete/" + id,
            type: "GET",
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
function Update(id, ID_Sc, type, GrandFather_id, Father_id) {
    var lan = $("#AllLangues").val().split('/');
    var name = "";
    for (var i = 0; i < lan.length - 1; i++) {
        if (i == lan.length - 2) {
            name += $("#Name" + type + lan[i] + id).val();
        } else {
            name += $("#Name" + type + lan[i] + id).val() + "/";
        }
    }
    var update = {
        ID_Sc: ID_Sc,
        ID_Me: id,
        Name: name,
        GrandFather_id: GrandFather_id,
        Father_id: Father_id,
        order: $("#order" + id).val(),
        isShowMenue: true,
        isShow: true
    }
    $.ajax({
        type: "post",
        contentType: "application/json; charset=utf-8",
        url: "/api/MenueApi/Update",
        data: JSON.stringify(update),
        contentType: "application/json;charset=utf-8",
        crossDomain: true,
        beforeSend: function () {
            fu_MyToast("success", "لطفا منتظر باشید");
        },
        complete: function () {
        },
        success: function (result) {
            if (result.status == 200 && result.message == true) {
                fu_MyToast("success", "عملیات انجام شد");
            } else {
                fu_MyToast("warning", result.message);
            }
        },
    })
}
function changeSubCatrgory(id) {
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        url: "/api/MenueApi/Get?type=GrandFather_id" + "&id=" + id,
        datatype: "json",
        success: function (result) {
            if (result.status == 200) {
                var html = "";
                for (var i = 0; i < result.message.length; i++) {
                    var data = result.message[i];
                    html += `<option value="${data.id}">${data.name}</option>`;
                }
                $("#Father_id").html(html)
            } else {
            }
        },
    })
}
function UpdateStatus(id) {
    var update = {
        ID_Sc: -1,
        ID_Me: id,
    }
    $.ajax({
        type: "post",
        contentType: "application/json; charset=utf-8",
        url: "/api/MenueApi/Update",
        data: JSON.stringify(update),
        contentType: "application/json;charset=utf-8",
        crossDomain: true,

        beforeSend: function () {
            fu_MyToast("success", "لطفا منتظر باشید");
        },
        complete: function () {
        },
        success: function (result) {
            if (result.status == 200 && result.message == true) {
                fu_MyToast("success", "عملیات انجام شد");
               window.location.reload();
            } else {
                fu_MyToast("warning", result.message);
            }
        },
    })

}