function setupMultiSelect(dropdownId, addBtnId, badgeContainerId, hiddenFieldId) {
    var selectedIds = [];

    $('#' + addBtnId).click(function () {
        var selectedId = $('#' + dropdownId).val();
        var selectedText = $('#' + dropdownId + ' option:selected').text();

        if (!selectedId || selectedIds.includes(selectedId)) return;

        selectedIds.push(selectedId);

        $('#' + badgeContainerId).append(
            `<span class="badge bg-primary text-white me-2 mb-1">
                ${selectedText}
                <button type="button" class="btn-close btn-close-white ms-2" aria-label="Remove" data-id="${selectedId}"></button>
            </span>`
        );

        updateHidden();
    });

    $('#' + badgeContainerId).on('click', '.btn-close', function () {
        var id = $(this).data('id').toString();
        selectedIds = selectedIds.filter(i => i !== id);
        $(this).parent().remove();
        updateHidden();
    });

    function updateHidden() {
        $('#' + hiddenFieldId).val(selectedIds.join(','));
    }
}
