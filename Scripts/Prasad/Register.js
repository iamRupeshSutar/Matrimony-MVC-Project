$(document).ready(function () {
    // Load Posted By dropdown
    $.ajax({
        url: '/User/GetPostedBy',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#postedby');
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
            alert('Failed to load "Posted By" list.');
        }
    });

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
            var dropdown = $('#personalmaritialstatus');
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
            var dropdown = $('#personalmothertoungue');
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

    //// ✅ Load Country dropdown
    //$.ajax({
    //    url: '/User/GetCountry',
    //    type: 'GET',
    //    success: function (data) {
    //        var dropdown = $('#personalcountry');
    //        dropdown.empty();
    //        dropdown.append($('<option>', {
    //            value: '',
    //            text: 'Select'
    //        }));
    //        $.each(data, function (index, item) {
    //            dropdown.append($('<option>', {
    //                value: item.Value,
    //                text: item.Text
    //            }));
    //        });
    //    },
    //    error: function () {
    //        alert('Failed to country  list.');
    //    }
    //});
    //// Load State on Country Change
    //$('#personalcountry').on('change', function () {
    //    var countryId = $(this).val();
    //    $('#personalstate').empty().append($('<option>', { value: '', text: 'Select State' }));
    //    $('#personalcity').empty().append($('<option>', { value: '', text: 'Select City' }));

    //    if (countryId) {
    //        $.ajax({
    //            url: '/User/GetState',
    //            type: 'GET',
    //            data: { countryId: countryId },
    //            success: function (data) {
    //                $.each(data, function (i, item) {
    //                    $('#personalstate').append($('<option>', {
    //                        value: item.Value,
    //                        text: item.Text
    //                    }));
    //                });
    //            },
    //            error: function () {
    //                alert('Failed to load state list.');
    //            }
    //        });
    //    }
    //});
    // ✅ Load Country dropdown
    // ✅ Load Country dropdown
    // Update the country dropdown initialization
    $.ajax({
        url: '/User/GetCountry',
        type: 'GET',
        success: function (data) {
            var countryDropdown = $('#personalcountry');
            var countryCodeDropdown = $('#countryCode');
            var phoneCodeDropdown = $('#phoneCode');

            // Clear all dropdowns
            countryDropdown.empty().append($('<option>', { value: '', text: 'Select Country' }));
            countryCodeDropdown.empty().append($('<option>', { value: '', text: 'Country Code' }));
            phoneCodeDropdown.empty().append($('<option>', { value: '', text: 'Phone Code' }));

            // Store country data for later use
            var countryData = {};

            $.each(data, function (index, item) {
                countryDropdown.append($('<option>', {
                    value: item.Value,
                    text: item.Text,
                    'data-countrycode': item.Extra1,
                    'data-phonecode': item.Extra2
                }));

                // Also add to country code and phone code dropdowns
                if (item.Extra1) {
                    countryCodeDropdown.append($('<option>', {
                        value: item.Extra1,
                        text: item.Extra1,
                        'data-countryid': item.Value
                    }));
                }

                if (item.Extra2) {
                    phoneCodeDropdown.append($('<option>', {
                        value: item.Extra2,
                        text: item.Extra2,
                        'data-countryid': item.Value
                    }));
                }

                // Store data for lookup
                countryData[item.Value] = {
                    countryCode: item.Extra1,
                    phoneCode: item.Extra2
                };
            });

            // Initialize custom selects
            initializeCustomSelect('#personalcountry');
            initializeCustomSelect('#countryCode');
            initializeCustomSelect('#phoneCode');

            // Add change event to update related fields
            $('#personalcountry').change(function () {
                var countryId = $(this).val();
                if (countryId && countryData[countryId]) {
                    var countryInfo = countryData[countryId];

                    // Set country code
                    $('#countryCode').val(countryInfo.countryCode).trigger('change');
                    if ($('#countryCode').closest('.custom-select-container').length) {
                        $('#countryCode').closest('.custom-select-container')
                            .find('.custom-select-value').text(countryInfo.countryCode || '-- Select --');
                    }

                    // Set phone code
                    $('#phoneCode').val(countryInfo.phoneCode).trigger('change');
                    if ($('#phoneCode').closest('.custom-select-container').length) {
                        $('#phoneCode').closest('.custom-select-container')
                            .find('.custom-select-value').text(countryInfo.phoneCode || '-- Select --');
                    }
                } else {
                    // Reset if no country selected
                    $('#countryCode').val('').trigger('change');
                    $('#phoneCode').val('').trigger('change');

                    if ($('#countryCode').closest('.custom-select-container').length) {
                        $('#countryCode').closest('.custom-select-container')
                            .find('.custom-select-value').text('Country Code');
                    }

                    if ($('#phoneCode').closest('.custom-select-container').length) {
                        $('#phoneCode').closest('.custom-select-container')
                            .find('.custom-select-value').text('Phone Code');
                    }
                }
            });

            // Add change events to country code and phone code to update country
            $('#countryCode').change(function () {
                var countryCode = $(this).val();
                if (countryCode) {
                    var countryId = $(this).find('option:selected').data('countryid');
                    if (countryId) {
                        $('#personalcountry').val(countryId).trigger('change');
                    }
                }
            });

            $('#phoneCode').change(function () {
                var phoneCode = $(this).val();
                if (phoneCode) {
                    var countryId = $(this).find('option:selected').data('countryid');
                    if (countryId) {
                        $('#personalcountry').val(countryId).trigger('change');
                    }
                }
            });
        },
        error: function () {
            alert('Failed to load country list.');
        }
    });

    // ✅ On Country Change → Fill State + Auto-fill Code & PhoneCode dropdowns
    $('#personalcountry').on('change', function () {
        var countryId = $(this).val();
        var selectedOption = $(this).find(':selected');

        // Reset dropdowns
        $('#countryCode').empty().append($('<option>', { value: '', text: 'Select Code' }));
        $('#phoneCode').empty().append($('<option>', { value: '', text: 'Select Phone Code' }));

        if (selectedOption.val()) {
            var cCode = selectedOption.data('countrycode');
            var pCode = selectedOption.data('phonecode');

            // Fill countryCode dropdown
            if (cCode) {
                $('#countryCode').append($('<option>', {
                    value: cCode,
                    text: cCode
                }));
            }

            // Fill phoneCode dropdown
            if (pCode) {
                $('#phoneCode').append($('<option>', {
                    value: pCode,
                    text: pCode
                }));
            }
        }

        // Reset state & city
        $('#personalstate').empty().append($('<option>', { value: '', text: 'Select State' }));
        $('#personalcity').empty().append($('<option>', { value: '', text: 'Select City' }));

        if (countryId) {
            $.ajax({
                url: '/User/GetState',
                type: 'GET',
                data: { countryId: countryId },
                success: function (data) {
                    $.each(data, function (i, item) {
                        $('#personalstate').append($('<option>', {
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
    $('#personalstate').on('change', function () {
        var stateId = $(this).val();
        $('#personalcity').empty().append($('<option>', { value: '', text: 'Select City' }));

        if (stateId) {
            $.ajax({
                url: '/User/GetCity',
                type: 'GET',
                data: { stateId: stateId },
                success: function (data) {
                    $.each(data, function (i, item) {
                        $('#personalcity').append($('<option>', {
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

    // ✅ Load Diet dropdown
    $.ajax({
        url: '/User/GetDiet',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#personaldiet');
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
            var dropdown = $('#personalbloodgroup');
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
            var dropdown = $('#personalheight');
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
        url: '/User/Getoccupation',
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
        url: '/User/GetReligion',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#personalreligion');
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
    $('#personalreligion').on('change', function () {
        var religionId = $(this).val();
        var castDropdown = $('#personalcast');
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
            var dropdown = $('#religioncountry');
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
    $('#religioncountry').on('change', function () {
        var countryId = $(this).val();
        $('#religionstate').empty().append($('<option>', { value: '', text: 'Select State' }));
        $('#religioncity').empty().append($('<option>', { value: '', text: 'Select City' }));

        if (countryId) {
            $.ajax({
                url: '/User/GetState',
                type: 'GET',
                data: { countryId: countryId },
                success: function (data) {
                    $.each(data, function (i, item) {
                        $('#religionstate').append($('<option>', {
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
    $('#religionstate').on('change', function () {
        var stateId = $(this).val();
        $('#religioncity').empty().append($('<option>', { value: '', text: 'Select City' }));

        if (stateId) {
            $.ajax({
                url: '/User/GetCity',
                type: 'GET',
                data: { stateId: stateId },
                success: function (data) {
                    $.each(data, function (i, item) {
                        $('#religioncity').append($('<option>', {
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
            var dropdown = $('#personalgotra');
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
        url: '/User/GetReligion',
        type: 'GET',
        success: function (data) {
            var dropdown = $('#partnerreligion');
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
    $('#partnerreligion').on('change', function () {
        var religionId = $(this).val();
        var castDropdown = $('#partnercast');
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
            // ✅ Load Marital Status dropdown
            $.ajax({
                url: '/User/GetMaritialStatus',
                type: 'GET',
                success: function (data) {
                    var dropdown = $('#partnermaritialstatus');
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
            // ✅ Load Country dropdown
            $.ajax({
                url: '/User/GetCountry',
                type: 'GET',
                success: function (data) {
                    var dropdown = $('#partnercountry');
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
            $('#partnercountry').on('change', function () {
                var countryId = $(this).val();
                $('#partnerstate').empty().append($('<option>', { value: '', text: 'Select State' }));
                $('#partnercity').empty().append($('<option>', { value: '', text: 'Select City' }));

                if (countryId) {
                    $.ajax({
                        url: '/User/GetState',
                        type: 'GET',
                        data: { countryId: countryId },
                        success: function (data) {
                            $.each(data, function (i, item) {
                                $('#partnerstate').append($('<option>', {
                                    value: item.Value,
                                    text: item.Text
                                }));
                            });
                        },
                        error: function () {
                            alert('Failed to load state list.');
                        }
                    });


                    // Load City on State Change
                    $('#partnerstate').on('change', function () {
                        var stateId = $(this).val();
                        $('#partnercity').empty().append($('<option>', { value: '', text: 'Select City' }));

                        if (stateId) {
                            $.ajax({
                                url: '/User/GetCity',
                                type: 'GET',
                                data: { stateId: stateId },
                                success: function (data) {
                                    $.each(data, function (i, item) {
                                        $('#partnercity').append($('<option>', {
                                            value: item.Value,
                                            text: item.Text
                                        }));
                                    });
                                },
                                error: function () {
                                    alert('Failed to load city list.');
                                }
                            });

                            $.ajax({
                                url: '/User/GetHeight',
                                type: 'GET',
                                success: function (data) {
                                    var dropdown = $('#partnerminheight');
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

                            $.ajax({
                                url: '/User/GetHeight',
                                type: 'GET',
                                success: function (data) {
                                    var dropdown = $('#partnermaxheight');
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
                            // ✅ Load Mother Toungue dropdown
                            $.ajax({
                                url: '/User/GetMotherTounge',
                                type: 'GET',
                                success: function (data) {
                                    var dropdown = $('#partnermothertoungue');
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

                            $.ajax({
                                url: '/User/Getincome',
                                type: 'GET',
                                success: function (data) {
                                    var dropdown = $('#partnerincome');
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
                                    var dropdown = $('#partnereducation');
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

                            $.ajax({
                                url: '/User/GetBodyType',
                                type: 'GET',
                                success: function (data) {
                                    var dropdown = $('#partnerbodytype');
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
                            $.ajax({
                                url: '/User/GetDiet',
                                type: 'GET',
                                success: function (data) {
                                    var dropdown = $('#partnerdiet');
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
                            $.ajax({
                                url: '/User/Getoccupation',
                                type: 'GET',
                                success: function (data) {
                                    var dropdown = $('#partnersector');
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
                                url: '/User/GetSkin',
                                type: 'GET',
                                success: function (data) {
                                    var dropdown = $('#partnerskin');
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
                                    alert('Failed to Skin list.');
                                }
                            });
                            // ✅ Load Country dropdown
                            $.ajax({
                                url: '/User/GetCountry',
                                type: 'GET',
                                success: function (data) {
                                    var dropdown = $('#carriercountry');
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
                            $('#carriercountry').on('change', function () {
                                var countryId = $(this).val();
                                $('#carrierstate').empty().append($('<option>', { value: '', text: 'Select State' }));
                                $('#carriercity').empty().append($('<option>', { value: '', text: 'Select City' }));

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
                                        },
                                        error: function () {
                                            alert('Failed to load state list.');
                                        }
                                    });
                                }
                            });

                            // Load City on State Change
                            $('#carrierstate').on('change', function () {
                                var stateId = $(this).val();
                                $('#carriercity').empty().append($('<option>', { value: '', text: 'Select City' }));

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
                                        },
                                        error: function () {
                                            alert('Failed to load city list.');
                                        }
                                    });
                                    $.ajax({
                                        url: '/User/Getincome',
                                        type: 'GET',
                                        success: function (data) {
                                            var dropdown = $('#carriersalary');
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
                                            var dropdown = $('#carriereducation');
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
                                    $('#carriereducation').on('change', function () {
                                        var qualificationId = $(this).val(); // <-- Correct variable name
                                        var courseDropdown = $('#carriercourse');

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

                                }
                            });


                            let selectedMotherTongueIds = [];

                            $(document).ready(function () {
                                // 1. Load dropdown values via AJAX
                                $.ajax({
                                    url: '/User/GetMotherTongues',  // Controller method to get list
                                    type: 'GET',
                                    success: function (data) {
                                        let ddl = $('#partnermothertoungue');
                                        ddl.empty().append('<option value="">Select Mother Tongue</option>');
                                        $.each(data, function (i, item) {
                                            ddl.append($('<option>', {
                                                value: item.Value,
                                                text: item.Text
                                            }));
                                        });
                                    }
                                });

                                // 2. Add button click
                                $('#btnAddMotherTongue').click(function () {
                                    let selectedId = $('#partnermothertoungue').val();
                                    let selectedText = $('#partnermothertoungue option:selected').text();

                                    if (selectedId && !selectedMotherTongueIds.includes(selectedId)) {
                                        selectedMotherTongueIds.push(selectedId);

                                        $('#selectedMotherTongues').append(`
                <span class="badge bg-primary m-1">
                    ${selectedText}
                    <span class="ms-1 text-white remove-mt" data-id="${selectedId}" style="cursor:pointer;">&times;</span>
                </span>`);

                                        $('#selectedMotherTongueIds').val(selectedMotherTongueIds.join(','));
                                        $('#partnermothertoungue').val('');
                                    }
                                });

                                // 3. Remove badge click
                                $(document).on('click', '.remove-mt', function () {
                                    let idToRemove = $(this).data('id').toString();
                                    selectedMotherTongueIds = selectedMotherTongueIds.filter(id => id !== idToRemove);
                                    $(this).parent().remove();
                                    $('#selectedMotherTongueIds').val(selectedMotherTongueIds.join(','));
                                });
                            });

                            //// Load Salary
                            //$.ajax({
                            //    url: '/User/GetSkin',
                            //    type: 'GET',
                            //    success: function (data) {
                            //        var ddl = $('#personalskin');
                            //        ddl.empty().append('<option value="">Select Skin </option>');
                            //        $.each(data, function (i, item) {
                            //            ddl.append($('<option>', {
                            //                value: item.Value,
                            //                text: item.Text
                            //            }));
                            //        });

                            //        $.ajax({
                            //            url: '/User/LoadPersonalDetail',
                            //            type: 'GET',
                            //            success: function (user) {
                            //                if (user && user.PersonalSkin)
                            //                    $('#personalskin').val(user.PersonalSkin);
                            //            }
                            //        });
                            //    }
                            //});
                            //// Load Salary
                            // Load Smoke Habits
                            // Load Smoke Habits
                            // Smoke
                            $.ajax({
                                url: '/User/GetHabit',   // singular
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
                                }
                            });

                            // Drink
                            $.ajax({
                                url: '/User/GetHabits',  // plural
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
                                }
                            });

                        }
                    });
                }
            });
        }
    });
});