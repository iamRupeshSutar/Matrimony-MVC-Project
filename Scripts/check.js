$(document).ready(function () {

    // Country Load
    $.ajax({
        url: '/User/GetCountry',
        type: 'GET',
        success: function (data) {
            var country = $('#carriercountry');
            country.empty().append('<option value="">Select Country</option>');

            $.each(data, function (i, item) {
                country.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            // Preselect if from session
            $.ajax({
                url: '/User/LoadCareerData',
                type: 'GET',
                success: function (user) {
                    if (user && user.CarrierCountry) {
                        $('#carriercountry').val(user.CarrierCountry).trigger('change');

                        setTimeout(function () {
                            $('#carrierstate').val(user.CarrierState).trigger('change');
                        }, 500);

                        setTimeout(function () {
                            $('#carriercity').val(user.CarrierCity);
                        }, 1000);
                    }
                }
            });
        }
    });

    // State Load
    $('#carriercountry').on('change', function () {
        var countryId = $(this).val();
        $('#carrierstate').empty().append('<option value="">Select State</option>');
        $('#carriercity').empty().append('<option value="">Select City</option>');

        if (countryId) {
            $.ajax({
                url: '/User/GetState',
                type: 'GET',
                data: { countryId: countryId },
                success: function (data) {
                    $.each(data, function (i, item) {
                        $('#carrierstate').append($('<option>', {
                            value: item.Value,
                            text: item.Text
                        }));
                    });
                }
            });
        }
    });

    // City Load
    $('#carrierstate').on('change', function () {
        var stateId = $(this).val();
        $('#carriercity').empty().append('<option value="">Select City</option>');

        if (stateId) {
            $.ajax({
                url: '/User/GetCity',
                type: 'GET',
                data: { stateId: stateId },
                success: function (data) {
                    $.each(data, function (i, item) {
                        $('#carriercity').append($('<option>', {
                            value: item.Value,
                            text: item.Text
                        }));
                    });
                }
            });
        }
    });
    // Country Load
    $.ajax({
        url: '/User/GetQualification',
        type: 'GET',
        success: function (data) {
            var education = $('#carriereducation');
            education.empty().append('<option value="">Select Education</option>');

            $.each(data, function (i, item) {
                education.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            // Preselect if from session
            $.ajax({
                url: '/User/LoadCareerData',
                type: 'GET',
                success: function (user) {
                    if (user && user.CarrierEducation) {
                        $('#carrierceducation').val(user.CarrierEducation).trigger('change');

                        setTimeout(function () {
                            $('#carriercourse').val(user.CarrierCourseName).trigger('change');
                        }, 500);

                       
                    }
                }
            });
        }
    });

    // State Load
    $('#carriereducation').on('change', function () {
        var qualificationid = $(this).val();
        $('#carriercourse').empty().append('<option value="">Select course</option>');
       

        if (qualificationid) {
            $.ajax({
                url: '/User/GetCourse',
                type: 'GET',
                data: { qualificationid: qualificationid },
                success: function (data) {
                    $.each(data, function (i, item) {
                        $('#carriercourse').append($('<option>', {
                            value: item.Value,
                            text: item.Text
                        }));
                    });
                }
            });
        }
    });
    // Load Salary
    $.ajax({
        url: '/User/Getincome',
        type: 'GET',
        success: function (data) {
            var ddl = $('#carriersalary');
            ddl.empty().append('<option value="">Select salary</option>');
            $.each(data, function (i, item) {
                ddl.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            $.ajax({
                url: '/User/LoadCareerData',
                type: 'GET',
                success: function (user) {
                    if (user && user.CarrierSalary)
                        $('#carriersalary').val(user.CarrierSalary);
                }
            });
        }
    });
    $.ajax({
        url: '/User/Getoccupation',
        type: 'GET',
        success: function (data) {
            var ddl = $('#carriersector');
            ddl.empty().append('<option value="">Select Sector</option>');
            $.each(data, function (i, item) {
                ddl.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            $.ajax({
                url: '/User/LoadCareerData',
                type: 'GET',
                success: function (user) {
                    if (user && user.CarrierSalary)
                        $('#carriersector').val(user.CarrierSalary);
                }
            });
        }
    });
    // Load Salary
    $.ajax({
        url: '/User/GetSkin',
        type: 'GET',
        success: function (data) {
            var ddl = $('#personalskin');
            ddl.empty().append('<option value="">Select Skin </option>');
            $.each(data, function (i, item) {
                ddl.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            $.ajax({
                url: '/User/LoadPersonalDetail',
                type: 'GET',
                success: function (user) {
                    if (user && user.CarrierSalary)
                        $('#personalskin').val(user.CarrierSalary);
                }
            });
        }
    });
    // Load Salary
    $.ajax({
        url: '/User/GetHabit',
        type: 'GET',
        success: function (data) {
            var ddl = $('#personalsmoke');
            ddl.empty().append('<option value="">Select Smoke</option>');
            $.each(data, function (i, item) {
                ddl.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            $.ajax({
                url: '/User/LoadPersonalDetail',
                type: 'GET',
                success: function (user) {
                    if (user && user.CarrierSalary)
                        $('#personalsmoke').val(user.CarrierSalary);
                }
            });
        }
    });
    // Load Salary
    $.ajax({
        url: '/User/GetHabit',
        type: 'GET',
        success: function (data) {
            var ddl = $('#personaldrink');
            ddl.empty().append('<option value="">Select Drink</option>');
            $.each(data, function (i, item) {
                ddl.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            $.ajax({
                url: '/User/LoadPersonalDetail',
                type: 'GET',
                success: function (user) {
                    if (user && user.CarrierSalary)
                        $('#personaldrink').val(user.CarrierSalary);
                }
            });
        }
    });
    // Load Salary
    $.ajax({
        url: '/User/GetDocumentType',
        type: 'GET',
        success: function (data) {
            var ddl = $('#documenttype');
            ddl.empty().append('<option value="">Select Document Type</option>');
            $.each(data, function (i, item) {
                ddl.append($('<option>', {
                    value: item.Value,
                    text: item.Text
                }));
            });

            $.ajax({
                url: '/User/LoadCareerData',
                type: 'GET',
                success: function (user) {
                    if (user && user.CarrierSalary)
                        $('#documenttype').val(user.CarrierSalary);
                }
            });
        }
    });
});
