$(document).ready(function () {
    $("#finalSubmitForm").submit(function (e) {
        e.preventDefault();
        var formData = $(this).serialize();

        $.ajax({
            type: "POST",
            url: "/User/SubmitAll",
            data: formData,
            success: function (response) {
                $("#submitMessage").html("Registration Completed Successfully!");
                $("#finalSubmitForm")[0].reset();
            },
            error: function () {
                $("#submitMessage").html("Something went wrong. Please try again.");
            }
        });
    });
});
