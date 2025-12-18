const passwordInput = document.getElementById("passwordInput");

const rules = {
    length: document.getElementById("rule-length"),
    lower: document.getElementById("rule-lower"),
    upper: document.getElementById("rule-upper"),
    number: document.getElementById("rule-number"),
    special: document.getElementById("rule-special")
};



//function jQueryAjaxDelete(form) {
//    if (confirm('Are you sure you want to delete this item?')) {
//        try {
//            $.ajax({
//                type: 'POST',
//                url: form.action,
//                data: new FormData(form),
//                contentType: false,
//                processData: false,
//                success: function (res) {
//                    if (res.isValid && res.redirectUrl) {
//                        window.location.href = res.redirectUrl; // إعادة التوجيه
//                        // لا داعي لعمل location.reload();
//                    } else {
//                        alert('حدث خطأ أثناء الحذف، يرجى المحاولة لاحقًا.');
//                    }
//                },
//                error: function (err) {
//                    console.error('حدث خطأ أثناء الحذف:', err);
//                    alert('حدث خطأ في الاتصال بالخادم.');
//                }
//            });
//        } catch (ex) {
//            console.error('Exception:', ex);
//            alert('حدث خطأ غير متوقع.');
//        }
//    }

//    return false; // لمنع إرسال الفورم بالطريقة التقليدية
//}



//jQueryAjaxDelete = form => {
//    if (confirm('Are you sure you want to delete this item?')) {
//        try {
//            $.ajax({
//                type: 'POST',
//                url: form.action,
//                data: new FormData(form),
//                contentType: false,
//                processData: false,
//                success: function (res) {
//                    if (res.isValid && res.redirectUrl) {
//                        window.location.href = res.redirectUrl; // ✅ إعادة التوجيه
//                        location.reload();
//                    } else {
//                        alert('An error occurred while deleting.');
//                    }
//                },
//                error: function (err) {
//                    console.error('Deletion error:', err);
//                }
//            });
//        } catch (ex) {
//            console.error('exception:', ex);
//        }
//    }

//    return false; // منع الإرسال العادي
//}

//ShowinModel = (url, title) => {
//    $.ajax({
//        type: "GET",
//        url: url,
//        success: function (res) {
//            $('#exampleModal .modal-body').html(res)
//            $('#exampleModal .modal-title').html(title)
//            $('#exampleModal').modal("show")
//        }
//    })
//}
//jQueryAjaxPost = form => {
//    try {
//        $.ajax({
//            type: 'POST',
//            url: form.action,
//            data: new FormData(form),
//            contentType: false,
//            processData: false,
//            success: function (res) {
//                if (res.isValid) {
//                    $('#view-all').html(res.html)
//                    $('#exampleModal .modal-body').html('');
//                    $('#exampleModal .modal-title').html('');
//                    $('#exampleModal').modal("hide");
//                    location.reload();
//                }
//                else
//                    $('#form-modal .modal-body').html(res.html);
//            },
//            error: function (err) {
//                console.log(err)
//            }
//        })
//        //to prevent default form submit event
//        return false;
//    } catch (ex) {
//        console.log(ex)
//    }
//}


//ShowinModelLG = (url, title) => {
//    $.ajax({
//        type: "GET",
//        url: url,
//        success: function (res) {
//            $('#exampleModalLG .modal-body').html(res)
//            $('#exampleModalLG .modal-title').html(title)
//            $('#exampleModalLG').modal("show")
//        }
//    })
//}

//jQueryAjaxPostLg = form => {
//    try {
//        $.ajax({
//            type: 'POST',
//            url: form.action,
//            data: new FormData(form),
//            contentType: false,
//            processData: false,
//            success: function (res) {
//                if (res.isValid) {
//                    // ✅ تصحيح السليكتور: لازم نضيف #
//                    $('#view-all').html(res.html);

//                    // ✅ تفريغ محتوى المودال وإغلاقه
//                    $('#exampleModalLG .modal-body').html('');
//                    $('#exampleModalLG .modal-title').html('');
//                    $('#exampleModalLG').modal("hide");

//                    // ✅ إعادة تحميل الصفحة
//                    location.reload();
//                } else {
//                    // ✅ في حالة فشل التحقق من صحة البيانات
//                    $('#exampleModalLG .modal-body').html(res.html);
//                }
//            },
//            error: function (err) {
//                console.error("خطأ أثناء الإرسال:", err);
//            }
//        });

//        // ✅ لمنع تنفيذ السلوك الافتراضي للفورم
//        return false;
//    } catch (ex) {
//        console.error("استثناء أثناء التنفيذ:", ex);
//    }
//}

