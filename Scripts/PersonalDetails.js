$(document).ready(function () {
    // Load Body Type dropdown
    $.ajax({
        url: '/User/GetBodyType',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#bodytype');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
        },
        error: function () {
            alert('Failed to load body type list.');
        }
    });

    // ✅ Load Marital Status dropdown
    $.ajax({
        url: '/User/GetMaritialStatus',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#maritialstatus');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
        },
        error: function () {
            alert('Failed to load marital status list.');
        }
    });

    // ✅ Load Mother Toungue dropdown
    $.ajax({
        url: '/User/GetMotherTounge',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#mothertoungue');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
        },
        error: function () {
            alert('Failed to load Mother Toungue list.');
        }
    });
    // ✅ Load Diet dropdown
    $.ajax({
        url: '/User/GetDiet',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#diet');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
        },
        error: function () {
            alert('Failed to load diet list.');
        }
    });
    // ✅ Load Bloo Group dropdown
    $.ajax({
        url: '/User/GetBloodGroup',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#bloodgroup');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
        },
        error: function () {
            alert('Failed to load blood group list.');
        }
    });
    // ✅ Load Height dropdown
    $.ajax({
        url: '/User/GetHeight',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#height');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
        },
        error: function () {
            alert('Failed to load height list.');
        }
    });
    // ✅ Load Country dropdown
    $.ajax({
        url: '/User/GetCountry',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#country');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
        },
        error: function () {
            alert('Failed to country  list.');
        }
    });
    // Load State on Country Change
    $('#country').on('change', function () {
        var countryId = $(this).val();
        $('#state').empty().append($('<option>', { value: '', text: 'Select State' }));
        $('#city').empty().append($('<option>', { value: '', text: 'Select City' }));

        if (countryId) {
            $.ajax({
                url: '/User/GetState',
                type: 'GET',
                data: { countryId: countryId },
                success: function (data) {
                    $.each(data, function (i, item) {
                        $('#state').append($('<option>', {
                            value: item.Value,
                            text: item.Text
                        }));
                    });
                },
                error: function () {
                    alert('Failed to load state list.');
                }
            });
        }
    });

    // Load City on State Change
    $('#state').on('change', function () {
        var stateId = $(this).val();
        $('#city').empty().append($('<option>', { value: '', text: 'Select City' }));

        if (stateId) {
            $.ajax({
                url: '/User/GetCity',
                type: 'GET',
                data: { stateId: stateId },
                success: function (data) {
                    $.each(data, function (i, item) {
                        $('#city').append($('<option>', {
                            value: item.Value,
                            text: item.Text
                        }));
                    });
                },
                error: function () {
                    alert('Failed to load city list.');
                }
            });
        }
    });
    $.ajax({
        url: '/User/Getoccupation',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#fatheroccupation');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
        },
        error: function () {
            alert('Failed to occupation list.');
        }
    });
    $.ajax({
        url: '/User/Getmotheroccupation',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#motheroccupation');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
        },
        error: function () {
            alert('Failed to occupation list.');
        }
    });
    $.ajax({
        url: '/User/Getincome',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#familyincome');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
        },
        error: function () {
            alert('Failed to income list.');
        }
    });
    $.ajax({
        url: '/User/GetQualification',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#education');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
        },
        error: function () {
            alert('Failed to qualification list.');
        }
    });
    // ✅ Load Course Dropdown when Education (Qualification) is selected
    $('#education').on('change', function () {
        var qualificationId = $(this).val(); // <-- Correct variable name
        var courseDropdown = $('#course');

        courseDropdown.empty().append($('<option>', {
            value: '',
            text: 'Select Course'
        }));

        if (qualificationId !== '') {
            $.ajax({
                url: '/User/GetCourse',
                type: 'GET',
                data: { qualificationid: qualificationId }, // ✅ Corrected parameter name
                success: function (data) {
                    $.each(data, function (i, item) {
                        courseDropdown.append($('<option>', {
                            value: item.Value,
                            text: item.Text
                        }));
                    });
                },
                error: function () {
                    alert('Failed to load course list.');
                }
            });
        }
    });
    var userCode = $('#userCode').val();  // Hidden field madhun value ghe

    $.ajax({
        url: '/User/SaveReligion',       // Controller method URL
        type: 'POST',
        data: {
            UserCode: userCode,
            ReligionId: $('#religion').val(),
            CasteId: $('#caste').val()
        },
        success: function () {
            // Success message or go to next step
            alert("Religion info saved!");
            // next step var redirect karu shakto
        }
    });

});