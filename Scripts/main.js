$(document).ready(function () {
    // Auto-load postedby dropdown on form load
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
            alert('Failed to load profile list.');
        }
    });
});
