$(document).ready(function () {
    // Get the URL for checking email existence from the form's data attribute.
    const checkEmailUrl = $('#registerForm').data('check-email-url');

    // --- FIELD REFERENCES ---
    const fields = {
        FullName: $('#FullName'),
        Email: $('#Email'),
        Password: $('#Password'),
        Gender: $('input[name="Gender"]'),
        DOB: $('#DOB'),
        postedby: $('#postedby')
    };

    // --- DYNAMICALLY LOAD 'PROFILE CREATED BY' OPTIONS ---
    const profileCreators = ["Self", "Parent", "Sibling", "Friend", "Relative"];
    fields.postedby.append('<option value="">Select an option</option>');
    profileCreators.forEach(creator => {
        fields.postedby.append(`<option value="${creator}">${creator}</option>`);
    });

    // --- VALIDATION HELPERS ---
    const showError = (field, message) => {
        const fieldId = field.is(':radio') ? field.attr('name') : field.attr('id');
        field.addClass('input-error');
        // For radio buttons, target the group's error message container
        const errorElement = $(`#${fieldId}Error`);
        errorElement.text(message);
    };

    const clearError = (field) => {
        const fieldId = field.is(':radio') ? field.attr('name') : field.attr('id');
        field.removeClass('input-error');
        $(`#${fieldId}Error`).text('');
    };

    const clearAllErrors = () => {
        Object.values(fields).forEach(field => clearError(field.first()));
    };

    // --- CLEAR ERROR ON INPUT ---
    $('input, select').on('input change', function () {
        clearError($(this));
    });

    // --- REAL-TIME EMAIL VALIDATION & EXISTENCE CHECK (DEBOUNCED) ---
    let emailCheckTimer;
    fields.Email.on('keyup', function () {
        clearTimeout(emailCheckTimer);
        const emailField = $(this);
        clearError(emailField); // Clear previous errors on new input

        emailCheckTimer = setTimeout(() => {
            const email = emailField.val().trim();
            if (email === "") return;

            // CORRECTED: Standard email regex
            const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            if (!emailRegex.test(email)) {
                showError(emailField, "Please enter a valid email format.");
                return;
            }

            if (checkEmailUrl) {
                $.post(checkEmailUrl, { email: email }, function (response) {
                    if (response.isTaken) {
                        isEmailTaken = true; // ❌ Mark as taken
                        showError(emailField, "");
                    } else {
                        isEmailTaken = false; // ✅ Email is available
                        clearError(emailField);
                    }
                });
            }

        }, 800); // Wait 800ms after user stops typing
    });

    // --- FORM VALIDATION LOGIC ---
    function validateForm() {
        clearAllErrors();
        // CORRECTED: Standard email regex
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        const nameRegex = /^[a-zA-Z\s.-]+$/;

        const validationRules = [
            { field: fields.FullName, check: (val) => !val, message: 'Full name is required.' },
            { field: fields.FullName, check: (val) => val && !nameRegex.test(val), message: 'Please enter a valid name (letters and spaces only).' },
            { field: fields.Email, check: (val) => !val, message: 'Email is required.' },
            { field: fields.Email, check: (val) => val && !emailRegex.test(val), message: 'Please enter a valid email format.' },
            { field: fields.Password, check: (val) => val.length < 6, message: 'Password must be at least 6 characters long.' },
            {
                field: fields.Password,
                check: (val) => val && !/[!@#$%^&*(),.?":{}|<>]/.test(val),
                message: 'Password must contain at least one special character (e.g., !@#$%).'
            },

            { field: fields.Gender, check: () => fields.Gender.filter(':checked').length === 0, message: 'Please select a gender.' },
            { field: fields.DOB, check: (val) => !val, message: 'Date of birth is required.' },
            {
                field: fields.DOB,
                check: (val) => {
                    if (!val) return false;
                    const today = new Date();
                    const birthDate = new Date(val);
                    if (birthDate > today) return true; // Future date is invalid
                    let age = today.getFullYear() - birthDate.getFullYear();
                    const m = today.getMonth() - birthDate.getMonth();
                    if (m < 0 || (m === 0 && today.getDate() < birthDate.getDate())) {
                        age--;
                    }
                    return age < 18;
                },
                message: 'You must be at least 18 years old.'
            },
            { field: fields.postedby, check: (val) => !val, message: 'Please select who created this profile.' }
        ];

        for (const rule of validationRules) {
            const fieldElement = rule.field.first(); // Use .first() for radio groups
            const value = fieldElement.is(':radio') ? null : (fieldElement.val() ? fieldElement.val().trim() : '');

            if (rule.check(value)) {
                showError(rule.field, rule.message);
                // Scroll the first invalid field into view smoothly
                fieldElement[0].scrollIntoView({ behavior: 'smooth', block: 'center' });
                return false; // Stop validation at the first error
            }
        }
        return true; // All valid
    }

    // --- BUTTON HANDLERS ---
    $('#btnClear').click(function () {
        $('#registerForm')[0].reset();
        clearAllErrors();
        Swal.fire({
            toast: true, icon: 'info', title: 'Form has been cleared!',
            position: 'top-end', showConfirmButton: false, timer: 2000, timerProgressBar: true
        });
    });

    $('#registerForm').submit(function (e) {
        e.preventDefault();

        if (validateForm()) {
            if (isEmailTaken) {
                // 👇 Show inline label-style error instead of SweetAlert
                showError(fields.Email, "This email is already registered. Please use a different one.");
                fields.Email[0].scrollIntoView({ behavior: 'smooth', block: 'center' });
                return;
            }

            // ✅ All clear: submit the form
            this.submit();
        }
    });


});
