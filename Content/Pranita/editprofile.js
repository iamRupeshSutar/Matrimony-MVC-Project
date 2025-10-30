//////////$('#CountryId').change(function () {
//////////    var countryId = $(this).val();
//////////    $.getJSON('/User/GetStateList', { countryId: countryId }, function (data) {
//////////        var stateDropdown = $('#StateId');
//////////        stateDropdown.empty().append('<option value="">Select</option>');
//////////        $.each(data, function (i, item) {
//////////            stateDropdown.append($('<option>', { value: item.Value, text: item.Text }));
//////////        });
//////////    });
//////////});
////////$(document).ready(function () {
////////    loadDropdown("/UserController/GetMaritalStatus", "#MaritalStatusId");
////////    loadDropdown("/UserController/GetProfileCreatedBy", "#ProfileCreatedById");
////////    loadDropdown("/UserController/GetMotherTongue", "#MotherTongueId");
////////    loadDropdown("/UserController/GetCountry", "#CountryId");
////////    loadDropdown("/UserController/GetBloodGroup", "#BloodGroupId");
////////    loadDropdown("/UserController/GetBodyType", "#BodyTypeId");
////////    loadDropdown("/UserController/GetSkinColor", "#SkinColorId");
////////    loadDropdown("/UserController/GetHeight", "#HeightId");
////////    loadDropdown("/UserController/GetHabit", "#HabitId");
////////    loadDropdown("/UserController/GetDiet", "#DietId");

////////    $("#CountryId").change(function () {
////////        var countryId = $(this).val();
////////        loadDropdown("/Main/GetState?countryId=" + countryId, "#StateId");
////////        $("#CityId").html('<option value="">Select City</option>'); // clear cities
////////    });

////////    $("#StateId").change(function () {
////////        var stateId = $(this).val();
////////        loadDropdown("/Main/GetCity?stateId=" + stateId, "#CityId");
////////    });
////////});

////////function loadDropdown(url, dropdownSelector) {
////////    $.getJSON(url, function (data) {
////////        $(dropdownSelector).empty();
////////        $(dropdownSelector).append($('<option>').val('').text('Select'));
////////        $.each(data, function (i, item) {
////////            $(dropdownSelector).append($('<option>').val(item.Value).text(item.Text));
////////        });
////////    });
////////}
////$(document).ready(function () {
////    loadDropdown("/UserController/GetMaritalStatus", "#MaritalStatusId");
////    loadDropdown("/UserController/GetProfileCreatedBy", "#ProfileCreatedById");
////    loadDropdown("/UserController/GetMotherTongue", "#MotherTongueId");
////    loadDropdown("/UserController/GetCountry", "#CountryId");
////    loadDropdown("/UserController/GetBloodGroup", "#BloodGroupId");
////    loadDropdown("/UserController/GetBodyType", "#BodyTypeId");
////    loadDropdown("/UserController/GetSkinColor", "#SkinColorId"); // Optional
////    loadDropdown("/UserController/GetHeight", "#HeightId");
////    loadDropdown("/UserController/GetHabit", "#HabitId");         // Optional
////    loadDropdown("/UserController/GetDiet", "#DietId");

////    $("#CountryId").change(function () {
////        let countryId = $(this).val();
////        loadDropdown("/Main/GetState?countryId=" + countryId, "#StateId");
////        $("#CityId").html('<option value="">Select City</option>');
////    });

////    $("#StateId").change(function () {
////        let stateId = $(this).val();
////        loadDropdown("/Main/GetCity?stateId=" + stateId, "#CityId");
////    });

////    function loadDropdown(url, selector) {
////        $.getJSON(url, function (data) {
////            $(selector).empty().append('<option value="">Select</option>');
////            $.each(data, function (i, item) {
////                $(selector).append($('<option>', { value: item.Value, text: item.Text }));
////            });
////        });
////    }
////});
////$.ajax({
////    url: '/Main/GetProfileCreatedBy',
////    type: 'GET',
////    success: function (data) {
////        var dropdown = $('#ProfileCreatedById');
////        dropdown.empty().append('<option value="">Select</option>');
////        $.each(data, function (i, item) {
////            dropdown.append('<option value="' + item.Id + '">' + item.Name + '</option>');
////        });
////    }
////});

//$(document).ready(function () {
//    loadDropdown("#MaritalStatusId", '/UserController/GetMaritalStatus');
//    loadDropdown("#ProfileCreatedById", '/UserController/GetProfileCreatedBy');
//    loadDropdown("#MotherTongueId", '/UserController/GetMotherTongue');
//    loadDropdown("#CountryId", '/UserController/GetCountries');

//    $("#CountryId").change(function () {
//        var countryId = $(this).val();
//        loadDropdown("#StateId", '/UserController/GetStates?countryId=' + countryId);
//        $("#CityId").empty();
//    });

//    $("#StateId").change(function () {
//        var stateId = $(this).val();
//        loadDropdown("#CityId", '/UserController/GetCities?stateId=' + stateId);
//    });

//    loadDropdown("#BloodGroupId", '/UserController/GetBloodGroups');
//    loadDropdown("#BodyTypeId", '/UserController/GetBodyTypes');
//    loadDropdown("#SkinColorId", '/UserController/GetSkinColors');
//    loadDropdown("#HeightId", '/UserController/GetHeights');
//    loadDropdown("#HabitId", '/UserController/GetHabits');
//    loadDropdown("#DietId", '/UserController/GetDiets');
//});

//function loadDropdown(selector, url) {
//    $.getJSON(url, function (data) {
//        $(selector).empty().append($('<option>').val('').text('--Select--'));
//        $.each(data, function (i, item) {
//            $(selector).append($('<option>').val(item.Id).text(item.Name));
//        });
//    });
//}
// /Scripts/edit-profile.js
//$(document).ready(function () {
//    $('#editProfileForm').on('submit', function (e) {
//        e.preventDefault();
//        // You can call an AJAX method here to submit updated data
//        alert("Form submitted. AJAX logic goes here.");
//    });
//});


//document.addEventListener("DOMContentLoaded", function () {
//    const tabButtons = document.querySelectorAll(".tab-section button");
//    const tabContents = document.querySelectorAll(".tab-content");

//    tabButtons.forEach(button => {
//        button.addEventListener("click", function () {
//            // Remove active class from all
//            tabButtons.forEach(btn => btn.classList.remove("active"));
//            tabContents.forEach(content => content.classList.remove("active"));

//            // Add to clicked one
//            this.classList.add("active");
//            const tabId = this.getAttribute("data-tab");
//            document.getElementById(tabId).classList.add("active");
//        });
//    });

//    // Trigger default tab
//    if (tabButtons.length > 0) {
//        tabButtons[0].click();
//    }
//});

//  Corrected AJAX URLs:
//$.ajax({
//    url: '/User/GetCountry',
//    type: 'GET',
//    success: function (data) {
//        let countryDropdown = $('#CountryId');
//        countryDropdown.empty().append('<option value="">-- Select Country --</option>');
//        $.each(data, function (i, country) {
//            countryDropdown.append($('<option>', {
//                value: country.Value,
//                text: country.Text
//            }));
//        });
//    },
//    error: function () {
//        alert('Error loading countries');
//    }
//});

//$('#CountryId').on('change', function () {
//    let countryId = $(this).val();
//    $('#StateId').empty().append('<option value="">-- Select State --</option>');
//    $('#CityId').empty().append('<option value="">-- Select City --</option>');

//    if (countryId) {
//        $.ajax({
//            url: '/User/GetState', // ✅ must match controller
//            type: 'GET',
//            data: { countryId: countryId },
//            success: function (data) {
//                $.each(data, function (i, state) {
//                    $('#StateId').append($('<option>', {
//                        value: state.Value,
//                        text: state.Text
//                    }));
//                });
//            },
//            error: function () {
//                alert('Error loading states');
//            }
//        });
//    }
//});


//$('#StateId').on('change', function () {
//    let stateId = $(this).val();
//    $('#CityId').empty().append('<option value="">-- Select City --</option>');

//    if (stateId) {
//        $.ajax({
//            url: '/User/GetCity',
//            type: 'GET',
//            data: { stateId: stateId },
//            success: function (data) {
//                $.each(data, function (i, city) {
//                    $('#CityId').append($('<option>', {
//                        value: city.Value,
//                        text: city.Text
//                    }));
//                });
//            },
//            error: function () {
//                alert('Error loading cities');
//            }
//        });
//    }
//});

//$(document).ready(function () {
//    // Store the model's initial values for CountryId, StateId, and CityId
//    var initialCountryId = $('#CountryId').val();
//    var initialStateId = $('#StateId').val();
//    var initialCityId = $('#CityId').val();

//    // Populate Country dropdown
//    $.ajax({
//        url: '/User/GetCountry',
//        type: 'GET',
//        success: function (data) {
//            let countryDropdown = $('#CountryId');
//            countryDropdown.empty().append('<option value="">-- Select Country --</option>');
//            $.each(data, function (i, country) {
//                countryDropdown.append($('<option>', {
//                    value: country.Value,
//                    text: country.Text
//                }));
//            });
//            // Set the initial selected country
//            if (initialCountryId) {
//                countryDropdown.val(initialCountryId);
//                // Trigger State population
//                loadStates(initialCountryId);
//            }
//        },
//        error: function () {
//            alert('Error loading countries');
//        }
//    });

//    // Handle Country change
//    $('#CountryId').on('change', function () {
//        let countryId = $(this).val();
//        $('#StateId').empty().append('<option value="">-- Select State --</option>');
//        $('#CityId').empty().append('<option value="">-- Select City --</option>');

//        if (countryId) {
//            loadStates(countryId);
//        }
//    });

//    // Handle State change
//    $('#StateId').on('change', function () {
//        let stateId = $(this).val();
//        $('#CityId').empty().append('<option value="">-- Select City --</option>');

//        if (stateId) {
//            loadCities(stateId);
//        }
//    });

//    // Function to load States
//    function loadStates(countryId) {
//        $.ajax({
//            url: '/User/GetState',
//            type: 'GET',
//            data: { countryId: countryId },
//            success: function (data) {
//                let stateDropdown = $('#StateId');
//                stateDropdown.empty().append('<option value="">-- Select State --</option>');
//                $.each(data, function (i, state) {
//                    stateDropdown.append($('<option>', {
//                        value: state.Value,
//                        text: state.Text
//                    }));
//                });
//                // Set the initial selected state
//                if (initialStateId) {
//                    stateDropdown.val(initialStateId);
//                    // Trigger City population
//                    loadCities(initialStateId);
//                }
//            },
//            error: function () {
//                alert('Error loading states');
//            }
//        });
//    }

//    // Function to load Cities
//    function loadCities(stateId) {
//        $.ajax({
//            url: '/User/GetCity',
//            type: 'GET',
//            data: { stateId: stateId },
//            success: function (data) {
//                let cityDropdown = $('#CityId');
//                cityDropdown.empty().append('<option value="">-- Select City --</option>');
//                $.each(data, function (i, city) {
//                    cityDropdown.append($('<option>', {
//                        value: city.Value,
//                        text: city.Text
//                    }));
//                });
//                // Set the initial selected city
//                if (initialCityId) {
//                    cityDropdown.val(initialCityId);
//                }
//            },
//            error: function () {
//                alert('Error loading cities');
//            }
//        });
//    }
//});



////Stepper Code
//$(document).ready(function () {
//    let currentStep = 0;

//    function showStep(index) {
//        $(".step-tab").removeClass("active");
//        $(".step-panel").removeClass("active-step");

//        $(".step-tab[data-step='" + index + "']").addClass("active");
//        $(".step-panel[data-step='" + index + "']").addClass("active-step");

//        currentStep = index;
//    }

//    $(".step-tab").click(function () {
//        let stepIndex = $(this).data("step");
//        showStep(stepIndex);
//    });

//    $(".next-step").click(function () {
//        if (currentStep < $(".step-panel").length - 1) {
//            showStep(currentStep + 1);
//        }
//    });

//    $(".prev-step").click(function () {
//        if (currentStep > 0) {
//            showStep(currentStep - 1);
//        }
//    });
//});

//$(document).ready(function () {
//    // Load countries
//    $.ajax({
//        url: '/User/GetCountry',
//        type: 'GET',
//        success: function (data) {
//            let countryDropdown = $('#CountryId');
//            countryDropdown.empty().append('<option value="">-- Select Country --</option>');
//            $.each(data, function (i, country) {
//                countryDropdown.append($('<option>', {
//                    value: country.Value,
//                    text: country.Text
//                }));
//            });

//            // Set the selected country and trigger state loading
//            let selectedCountryId = '@Model.CountryId';
//            if (selectedCountryId) {
//                countryDropdown.val(selectedCountryId).trigger('change');
//            }
//        },
//        error: function () {
//            alert('Error loading countries');
//        }
//    });

//    // Load states when country changes
//    $('#CountryId').on('change', function () {
//        let countryId = $(this).val();
//        $('#StateId').empty().append('<option value="">-- Select State --</option>');
//        $('#CityId').empty().append('<option value="">-- Select City --</option>');

//        if (countryId) {
//            $.ajax({
//                url: '/User/GetState',
//                type: 'GET',
//                data: { countryId: countryId },
//                success: function (data) {
//                    $.each(data, function (i, state) {
//                        $('#StateId').append($('<option>', {
//                            value: state.Value,
//                            text: state.Text
//                        }));
//                    });

//                    // Set the selected state and trigger city loading
//                    let selectedStateId = '@Model.StateId';
//                    if (selectedStateId) {
//                        $('#StateId').val(selectedStateId).trigger('change');
//                    }
//                },
//                error: function () {
//                    alert('Error loading states');
//                }
//            });
//        }
//    });

//    // Load cities when state changes
//    $('#StateId').on('change', function () {
//        let stateId = $(this).val();
//        $('#CityId').empty().append('<option value="">-- Select City --</option>');

//        if (stateId) {
//            $.ajax({
//                url: '/User/GetCity',
//                type: 'GET',
//                data: { stateId: stateId },
//                success: function (data) {
//                    $.each(data, function (i, city) {
//                        $('#CityId').append($('<option>', {
//                            value: city.Value,
//                            text: city.Text
//                        }));
//                    });

//                    // Set the selected city
//                    let selectedCityId = '@Model.CityId';
//                    if (selectedCityId) {
//                        $('#CityId').val(selectedCityId);
//                    }
//                },
//                error: function () {
//                    alert('Error loading cities');
//                }
//            });
//        }
//    });

//    // Form submission
//    $('#editProfileForm').on('submit', function (e) {
//        e.preventDefault();
//        $.ajax({
//            url: '/User/UpdateProfile',
//            type: 'POST',
//            data: $(this).serialize(),
//            success: function (response) {
//                if (response.success) {
//                    alert(response.message);
//                    window.location.href = '/User/EditProfile';
//                } else {
//                    alert(response.message);
//                }
//            },
//            error: function () {
//                alert('Error updating profile');
//            }
//        });
//    });
//});


// Country → State → City cascading
$(document).ready(function () {
    const selectedCountryId = '@Model.CountryId';
    const selectedStateId = '@Model.StateId';
    const selectedCityId = '@Model.CityId';

    console.log("Model Binding:", selectedCountryId, selectedStateId, selectedCityId);

    // Load Countries
    $.ajax({
        url: '/Main/GetCountries',
        type: 'GET',
        success: function (data) {
            $('#CountryId').empty().append('<option value="">Select Country</option>');
            $.each(data, function (i, country) {
                $('#CountryId').append('<option value="' + country.Value + '">' + country.Text + '</option>');
            });
            $('#CountryId').val(selectedCountryId).trigger('change');
        }
    });

    // Country change → load States
    $('#CountryId').on('change', function () {
        var countryId = $(this).val();
        if (countryId) {
            $.ajax({
                url: '/Main/GetStates?countryId=' + countryId,
                type: 'GET',
                success: function (data) {
                    $('#StateId').empty().append('<option value="">Select State</option>');
                    $.each(data, function (i, state) {
                        $('#StateId').append('<option value="' + state.Value + '">' + state.Text + '</option>');
                    });
                    $('#StateId').val(selectedStateId).trigger('change');
                }
            });
        }
    });

    // State change → load Cities
    $('#StateId').on('change', function () {
        var stateId = $(this).val();
        if (stateId) {
            $.ajax({
                url: '/Main/GetCities?stateId=' + stateId,
                type: 'GET',
                success: function (data) {
                    $('#CityId').empty().append('<option value="">Select City</option>');
                    $.each(data, function (i, city) {
                        $('#CityId').append('<option value="' + city.Value + '">' + city.Text + '</option>');
                    });
                    $('#CityId').val(selectedCityId);
                }
            });
        }
    });
});

//  Personal Details Form Submit with SweetAlert (Only After Update Click)
$(document).ready(function () {
    $('#btnUpdate').on('click', function (e) {
        e.preventDefault();

        let formData = $('#editProfileForm').serialize();

        $.ajax({
            url: '/User/EditProfile',
            method: 'POST',
            data: formData,
            success: function (res) {
                if (res && res.success === true) {
                    Swal.fire({
                        icon: 'success',
                        title: 'Updated!',
                        text: 'Personal details saved successfully.'
                    }).then(() => {
                        // Redirect or tab switch if needed
                        window.location.href = '/Main/FamilyLifestyle?userCode=' + '@Model.UserCode';
                    });
                } else {
                    Swal.fire({
                        icon: 'error',
                        title: 'Error!',
                        text: 'Profile update failed. Please check your inputs.'
                    });
                }
            },
            error: function (err) {
                console.error("AJAX error:", err);
                Swal.fire({
                    icon: 'error',
                    title: 'Error!',
                    text: 'An error occurred while updating the profile.'
                });
            }
        });
    });
});

//  Family & Lifestyle Submit
$(document).ready(function () {
    $('#familyLifestyleForm').submit(function (e) {
        e.preventDefault();

        var form = $(this);
        $.ajax({
            url: form.attr('action'),
            type: 'POST',
            data: form.serialize(),
            success: function (response) {
                Swal.fire({
                    icon: 'success',
                    title: 'Updated!',
                    text: 'Family & Lifestyle details saved successfully.'
                }).then(() => {
                    window.location.href = '/User/ReligionAstrology';
                });
            },
            error: function () {
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'Something went wrong.'
                });
            }
        });
    });
});
//Partner Preference
$(document).ready(function () {
    $("#btnUpdateReligion").on("click", function (e) {
        e.preventDefault(); // default form submit थांबव

        // थेट redirect Partner Preference पेजवर
        window.location.href = '/User/PartnerPreference?userCode=' + '@Model.UserCode';
    });
});












//  Stepper
$(document).ready(function () {
    let currentStep = 0;
    const steps = $(".step-content");
    const stepHeaders = $(".step");

    function showStep(index) {
        steps.removeClass("active-step");
        steps.eq(index).addClass("active-step");

        stepHeaders.removeClass("active");
        stepHeaders.eq(index).addClass("active");
    }

    $(".next-step").click(function () {
        if (currentStep < steps.length - 1) {
            currentStep++;
            showStep(currentStep);
        }
    });

    $(".prev-step").click(function () {
        if (currentStep > 0) {
            currentStep--;
            showStep(currentStep);
        }
    });

    showStep(currentStep);
});

//  Tab click (manual tab switcher)
$(document).ready(function () {
    $('.step-tab').click(function () {
        $('.step-tab').removeClass('active');
        $(this).addClass('active');

        const step = $(this).data('step');
        const userCode = '@Model.UserCode';

        let url = '';
        switch (step) {
            case 0:
                url = '/User/PersonalDetails?userCode=' + userCode;
                break;
            case 1:
                url = '/Main/FamilyLifestyle?userCode=' + userCode;
                break;
            // Add more cases as needed
        }

        if (url) {
            $('#tab-content').load(url);
        }
    });
});

//  Upload/Delete Photo Actions
$(document).ready(function () {
    $('.upload-btn').on('click', function () {
        alert('Upload Photo clicked!');
    });

    $('.delete-btn').on('click', function () {
        alert('Delete Photo clicked!');
    });
});

// ❌ REMOVE THIS: This was causing the unwanted popup
// $(document).ready(function () {
//     var successMessage = '@TempData["Success"]';
//     if (successMessage) {
//         Swal.fire({
//             icon: 'success',
//             title: 'Success',
//             text: successMessage,
//         });
//     }
// });



            