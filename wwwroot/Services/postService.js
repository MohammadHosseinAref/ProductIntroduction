$(function () {
    var lan = $("#AllLangues").val().split('/');
    for (var i = 0; i < lan.length - 1; i++) {
        $("#txtEditor" + lan[i]).Editor();
    }
    if ($("#typeSave").val() == "subCategory") {
        getFather($("#GrandFather_id").val());
    }
    // Multiple images preview in browser
    var imagesPreview = function (input, placeToInsertImagePreview) {

        if (input.files) {
            var filesAmount = input.files.length;

            for (i = 0; i < filesAmount; i++) {
                var reader = new FileReader();

                reader.onload = function (event) {
                    $($.parseHTML('<img>')).attr('src', event.target.result).addClass("img-responsive").prop("width", "400").prop("height", "200").css("margin-right", "100px").css("margin-top", "20px").appendTo(placeToInsertImagePreview);
                }

                reader.readAsDataURL(input.files[i]);
            }
        }

    };
    $('#gallery-photo-add').on('change', function () {
        imagesPreview(this, 'div.gallery');
    });

})
$("#formPosts").submit(function (event) {
    event.preventDefault();
    setName("Title");
    setName("Description");
    getBody();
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
function setName(id) {
    var lan = $("#AllLangues").val().split('/');
    var value = "";
    for (var i = 0; i < lan.length - 1; i++) {
        value += $("#" + id + lan[i]).val() + "/";
    }
    $("#setData" + id).val(value.substring(0, value.length - 1));
}
function getBody() {
    var lan = $("#AllLangues").val().split('/');
    var value = "";
    for (var i = 0; i < lan.length - 1; i++) {
        value += document.getElementsByClassName("Editor-editor")[i].innerHTML + "__*TheEndFile*__";
    }
    $("#setDataBody").val(value.substring(0, value.length - 16));
}
function getGrandFather(id) {
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        url: "/api/MenueApi/Get?type=GrandFather_id" + "&id=" + id,
        datatype: "json",
        success: function (result) {
            if (result.status == 200) {
                if (result.message.length > 0) {
                    var html = ``;
                    for (var i = 0; i < result.message.length; i++) {
                        var data = result.message[i];
                        html += `<option value="${data.id}">${data.name}</option>`;
                    }
                    $("#GrandFather_id").html(html)

                    if ($("#typeSave").val() == "subCategory") {
                        getFather(result.message[0].id);
                    }
                } else {
                    $("#Father_id").html("")
                    $("#GrandFather_id").html("")
                    
                }
            } else {
            }
        },
    })
}
function getFather(id) {
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        url: "/api/MenueApi/Get?type=Father_id" + "&id=" + id,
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
function DeleteItem(id) {
    var result = confirm("آیا از حذف اطمینان دارید؟");
    if (result) {
        $.ajax({
            url: "/api/PostApi/Delete/" + id,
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
function UpdateStatus(id) {
    var update = {
        ID_P: id,
        ID_Me: -1,
    }
    $.ajax({
        type: "post",
        contentType: "application/json; charset=utf-8",
        url: "/api/PostApi/Update",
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