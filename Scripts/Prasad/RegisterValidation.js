
    $(document).ready(function () {
        const form = document.getElementById('registerForm');

        // Prevent numbers in Full Name
        $('#FullName').on('keypress', function (e) {
            var charCode = e.which;
            if (
                (charCode >= 65 && charCode <= 90) ||  // A-Z
                (charCode >= 97 && charCode <= 122) || // a-z
                charCode === 32                        // space
            ) {
                return true;
            } else {
                e.preventDefault();
                return false;
            }
        });

        $("input[type=submit]").click(function (e) {
            e.preventDefault();

            // HTML5 validation
            if (!form.checkValidity()) {
                form.classList.add('was-validated');

                // Gender manual validation
                if (!$("input[name='Gender']:checked").val()) {
                    $('#genderValidation').removeClass("d-none");
                } else {
                    $('#genderValidation').addClass("d-none");
                }

                return;
            }

            // Gender recheck
            var gender = $("input[name='Gender']:checked").val();
            if (!gender) {
                $('#genderValidation').removeClass("d-none");
                return;
            } else {
                $('#genderValidation').addClass("d-none");
            }

            // Email availability check before submit
            var email = $('#Email').val().trim();

            $.ajax({
                url: '/User/IsEmailAvailable',
                type: 'POST',
                data: { email: email },
                success: function (isAvailable) {
                    if (!isAvailable) {
                        $('#Email').addClass('is-invalid');
                        $('#email-taken-feedback').removeClass('d-none');
                        return;
                    }

                    // Submit the form
                    form.submit();
                    Swal.fire("Success", "Registered Successfully!", "success");
                },
                error: function () {
                    alert("Server error while checking email.");
                }
            });
        });
    });

