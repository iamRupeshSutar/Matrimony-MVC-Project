//$(document).ready(function () {
//    // ✅ Initialize Flatpickr with datetime
//    flatpickr("#weddingDate", {
//        enableTime: true,
//        dateFormat: "Y-m-d H:i", // Matches SQL DateTime format
//        time_24hr: true,
//        defaultHour: 12,
//        defaultMinute: 0
//    });

//    // ✅ Upload events bind
//    bindUploadEvents();

//    // ✅ Form submit validation
//    $("#successStoryForm").submit(function (e) {
//        var dateValue = $("#weddingDate").val();

//        if (!dateValue) {
//            alert("Please select wedding date and time.");
//            e.preventDefault(); // stop form submission
//            return false;
//        }

//        // Optional: Validate datetime format (regex or length)
//        // Example check for minimum length (e.g., 16 chars like "2025-07-17 13:00")
//        if (dateValue.length < 16) {
//            alert("Please select a valid wedding date and time.");
//            e.preventDefault();
//            return false;
//        }

//        return true;
//    });



//    // ✅ Upload events bind
//    bindUploadEvents();
//});

//// ✅ File Upload Button and File List Display
//function bindUploadEvents() {
//    // Upload button triggers file input
//    $(document).on('click', '.GZ-upload-button', function (e) {
//        e.preventDefault();
//        e.stopPropagation();

//        // ✅ remove this line from here: $('#mediaUpload').val(null);
//        $('#mediaUpload').click();
//    });

//    // File selected and shown
//    $(document).on('change', '#mediaUpload', function (e) {
//        e.stopPropagation();

//        const fileListContainer = $("#fileList");
//        fileListContainer.empty();

//        const files = this.files;

//        // ✅ Clear the previous file value here
//        if (files.length === 0) {
//            // If no file selected (user canceled), do nothing
//            return;
//        }

//        for (let i = 0; i < files.length; i++) {
//            console.log("File selected:", files[i].name);
//            fileListContainer.append(`<div><span>${files[i].name}</span></div>`);
//        }
//    });
//}










//$(document).ready(function () {
//    // ✅ Initialize Flatpickr with datetime
//    flatpickr("#weddingDate", {
//        enableTime: true,
//        dateFormat: "Y-m-d H:i", // Matches SQL DateTime format
//        time_24hr: true,
//        defaultHour: 12,
//        defaultMinute: 0
//    });

//    // ✅ Upload events bind only once
//    bindUploadEvents();

//    // ✅ Form submit validation
//    $("#successStoryForm").submit(function (e) {
//        var dateValue = $("#weddingDate").val();

//        if (!dateValue) {
//            alert("Please select wedding date and time.");
//            e.preventDefault();
//            return false;
//        }

//        if (dateValue.length < 16) {
//            alert("Please select a valid wedding date and time.");
//            e.preventDefault();
//            return false;
//        }

//        return true;
//    });
//});

//// ✅ File Upload Button and File List Display
//function bindUploadEvents() {
//    // ✅ Upload button triggers file input
//    $(document).on('click', '.GZ-upload-button', function (e) {
//        e.preventDefault();
//        e.stopPropagation();

//        // ✅ Reset file input value so selecting same file again triggers 'change' event
//        const fileInput = $('#mediaUpload');
//        fileInput.val(''); // clear previous selection
//        fileInput.click(); // open file dialog
//    });

//    // ✅ File selected and shown
//    $(document).on('change', '#mediaUpload', function () {
//        const fileListContainer = $("#fileList");
//        const files = this.files;

//        // ✅ Clear previous list
//        fileListContainer.empty();

//        if (files.length > 0) {
//            $('#mediaError').text('');
//            $('.GZ-media-upload-box').removeClass('input-error');
//            fileListContainer.append(`<div><i class="fas fa-file-alt"></i> <span>Selected: ${files[0].name}</span></div>`);
//        }
//    });
//}

//// ✅ SweetAlert message after submission
//document.addEventListener("DOMContentLoaded", function () {
//    const msg = document.getElementById("storyMsg")?.value;
//    if (msg && msg.includes("Story submitted")) {
//        Swal.fire({
//            icon: 'success',
//            title: 'Thank You for Sharing!',
//            text: 'Your love story has been successfully submitted 💖',
//            confirmButtonText: 'Close',
//            customClass: {
//                popup: 'animated fadeInDown'
//            }
//        });
//    }
//});

//document.addEventListener("DOMContentLoaded", function () {
//    const msg = document.getElementById("storyMsg")?.value;

//    if (msg && msg.includes("Story submitted")) {
//        Swal.fire({
//            icon: 'success',
//            title: 'Thank You for Sharing!',
//            text: 'Your love story has been successfully submitted 💖',
//            confirmButtonText: 'Close',
//            customClass: {
//                popup: 'animated fadeInDown'
//            }
//        });
//    }
//});

//$(document).ready(function () {
//    flatpickr("#weddingDate", {
//        enableTime: true,
//        dateFormat: "Y-m-d H:i",
//        time_24hr: true
//    });

//    // Submit validation
//    $("#successStoryForm").submit(function (e) {
//        let isValid = true;

//        // Clear old messages
//        $(".text-danger").text("");
//        $(".city-error, .desc-error, .date-error").remove(); // Remove additional inserted spans

//        const groom = $("input[name='GroomName']").val().trim();
//        const bride = $("input[name='BrideName']").val().trim();
//        const city = $("input[name='CityName']").val().trim();
//        const desc = $("#Description").val().trim();
//        const weddingDate = $("#weddingDate").val().trim();
//        const media = $("#mediaUpload")[0].files.length;

//        const nameRegex = /^[A-Za-z\s]+$/;

//        // Groom name
//        if (!groom) {
//            $("#groomError").text("Groom name is required.");
//            isValid = false;
//        } else if (!nameRegex.test(groom)) {
//            $("#groomError").text("Only alphabets allowed.");
//            isValid = false;
//        }

//        // Bride name
//        if (!bride) {
//            $("#brideError").text("Bride name is required.");
//            isValid = false;
//        } else if (!nameRegex.test(bride)) {
//            $("#brideError").text("Only alphabets allowed.");
//            isValid = false;
//        }

//        // City name
//        if (!city) {
//            $("input[name='CityName']").after("<span class='text-danger city-error'>City is required.</span>");
//            isValid = false;
//        }

//        // Description
//        if (!desc || desc.length < 10) {
//            $("#Description").after("<span class='text-danger desc-error'>Minimum 10 characters required.</span>");
//            isValid = false;
//        }

//        // Wedding date
//        if (!weddingDate || weddingDate.length < 16) {
//            $("#weddingDate").after("<span class='text-danger date-error'>Please select a valid date & time.</span>");
//            isValid = false;
//        }

//        // Media file
//        if (media === 0) {
//            $("#mediaError").text("Please upload at least one file.");
//            isValid = false;
//        }

//        if (!isValid) {
//            e.preventDefault(); // Block form submission
//        }
//    });
//});





