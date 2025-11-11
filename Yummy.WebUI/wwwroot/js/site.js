
$(document).ready(function () {
    $("#messageForm").on("submit", function (e) {
        e.preventDefault();

        const formData = {
            NameSurname: $("input[name='name']").val(),
            Email: $("input[name='email']").val(),
            Subject: $("input[name='subject']").val(),
            MessageDetails: $("textarea[name='messageDetails']").val()
        };

        $.ajax({
            url: "/Message/AddWithForm",
            type: "POST",
            data: JSON.stringify(formData),
            contentType: "application/json",
            success: function (res) {
                $("#result").html(`<p style='color:green'>${res.message}</p>`);
                $("#messageForm")[0].reset();
            },
            error: function (xhr) {
                $("#result").html("<p style='color:red'>Bir hata oluştu!</p>");
                console.error(xhr.responseText);
            }
        });
    });
});
