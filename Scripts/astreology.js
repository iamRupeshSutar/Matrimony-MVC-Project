// ✅ Load Religion Dropdown on Page Load
$(document).ready(function () {
    $.ajax({
        url: '/User/GetReligion',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#religion');
            dropdown.empty().append($('<option>', {
                value: '',
                text: 'Select Religion'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
        },
        error: function () {
            alert('Failed to load religion list.');
        }
    });

    // ✅ Load Cast Dropdown when Religion is selected
    $('#religion').on('change', function () {
        var religionId = $(this).val();
        var castDropdown = $('#cast');
        castDropdown.empty().append($('<option>', {
            value: '',
            text: 'Select Caste'
        }));

        if (religionId !== '') {
            $.ajax({
                url: '/User/GetCast',
                type: 'GET',
                data: { religionId: religionId },
                success: function (data) {
                    $.each(data, function (i, item) {
                        castDropdown.append($('<option>', {
                            value: item.Value,
                            text: item.Text
                        }));
                    });
                },
                error: function () {
                    alert('Failed to load caste list.');
                }
            });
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
    // ✅ Load Height dropdown
    $.ajax({
        url: '/User/GetGotra',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#gotra');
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
            alert('Failed to load gotra list.');
        }
    });
    $.ajax({
        url: '/User/GetHabit',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#personalsmoke');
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
});
