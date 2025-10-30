$(document).ready(function () {
    // ===================================================================
    // SECTION 1: STORY FILTERING AND "LOAD MORE" LOGIC
    // ===================================================================
    const itemsToShow = 8;
    const loadMoreItems = 4;
    let visibleCount = itemsToShow;
    let currentFilter = "all";

    function getFilteredCards(filterType) {
        return $(".story-card").filter(function () {
            const mediaType = $(this).data("mediatype");
            if (filterType === "all") return true;
            if (filterType === "photo") return mediaType == 0 || mediaType === "0";
            if (filterType === "video") return mediaType == 1 || mediaType === "1";
        });
    }

    function applyFilter(filterType) {
        currentFilter = filterType;
        visibleCount = itemsToShow;

        if (currentFilter === 'my-story') {
            $('#storiesGrid, .load-more-container').hide();
            $("#myStoryDiv").load('/User/MyStoryPartial', function () {
                $(this).show();
            });
            return;
        }

        $('#myStoryDiv').hide();
        $('#storiesGrid, .load-more-container').show();

        const allCards = $(".story-card");
        allCards.hide();

        const filtered = getFilteredCards(currentFilter);
        filtered.slice(0, visibleCount).fadeIn();

        if (filtered.length > visibleCount) {
            $("#loadMoreBtn").show();
        } else {
            $("#loadMoreBtn").hide();
        }
    }

    $(".filter-buttons").on('click', '.button', function () {
        const button = $(this);
        if (button.hasClass('add-story')) {
            return; // The 'Add Story' modal has its own click handler
        }
        $(".filter-buttons .button").removeClass("active");
        button.addClass("active");
        const filter = button.data("filter");
        applyFilter(filter);
    });

    $("#loadMoreBtn").click(function () {
        const filtered = getFilteredCards(currentFilter);
        const nextItems = filtered.slice(visibleCount, visibleCount + loadMoreItems);
        nextItems.fadeIn();
        visibleCount += nextItems.length;
        if (visibleCount >= filtered.length) {
            $("#loadMoreBtn").hide();
        }
    });

    applyFilter("all");

    // ===================================================================
    // SECTION 2: "ADD YOUR STORY" MODAL (FUNCTIONALITY RESTORED)
    // ===================================================================
    let lastFilter = "all";
    let lastScrollPos = 0;

    $('#openStoryModal').click(function () {
        lastScrollPos = window.scrollY;
        lastFilter = $(".filter-buttons .button.active").data("filter") || "all";

        // Load Add Story partial view
        $.get('/User/_AddToStory', function (data) {
            $('#storyModalContainer').html(data);
            $('.GZ-overlay').fadeIn();
            $('body').css('overflow', 'hidden');

            // FINAL FIX: Use the 'disable' option for a more robust validation
            flatpickr("#weddingDate", {
                dateFormat: "Y-m-d",
                disable: [
                    function (date) {
                        // return true to disable dates
                        return date > new Date();
                    }
                ]
            });
        }).fail(function () {
            alert("Could not load the 'Add Story' form.");
        });
    });


    // Use event delegation for the upload button inside the modal
    $(document).on('click', '.GZ-upload-button', function (e) {
        e.preventDefault();
        // The file input must exist in your _AddToStory.cshtml partial view
        $("#mediaUpload").click();
    });

    // Use event delegation to show the selected file name
    $(document).on("change", "#mediaUpload", function () {
        const fileListContainer = $("#fileList"); // Must exist in partial
        fileListContainer.empty();
        const files = this.files;
        if (files && files.length > 0) {
            fileListContainer.append(`<div><span>${files[0].name}</span></div>`);
        }
    });

    // Close modal button
    $(document).on("click", "#GZCloseButton", function () {
        $(".GZ-overlay").fadeOut(function () {
            $('#storyModalContainer').empty(); // Clean up modal content
        });
        $('body').css('overflow', 'auto');
        window.scrollTo({ top: lastScrollPos, behavior: 'smooth' });
    });

    // ===================================================================
    // SECTION 3: SWEETALERT TOAST NOTIFICATIONS
    // ===================================================================
    // This section is commented out as it exists in the main CSHTML file.
    // Keeping both would show duplicate notifications.

    // ===================================================================
    // SECTION 4: IN-PLACE EDITING FOR "MY STORY"
    // ===================================================================
    const storyContainer = $('#myStoryDiv');

    storyContainer.on('click', '.edit-btn', function (e) {
        e.preventDefault();
        const card = $(this).closest('.my-story-card');
        card.find('.view-mode').hide();
        card.find('.edit-mode').show();

        // MODIFIED: Initialize flatpickr for the in-place edit date input.
        const dateInput = card.find('.edit-wedding-date');
        if (dateInput.length > 0) {
            // FINAL FIX: Use the 'disable' option for a more robust validation
            flatpickr(dateInput[0], {
                dateFormat: "Y-m-d",
                disable: [
                    function (date) {
                        // return true to disable dates
                        return date > new Date();
                    }
                ]
            });
        }
    });

    storyContainer.on('click', '.cancel-btn', function (e) {
        e.preventDefault();
        const card = $(this).closest('.my-story-card');
        card.find('.edit-mode').hide();
        card.find('.view-mode').show();
    });

    storyContainer.on('click', '.save-btn', function (e) {
        e.preventDefault();
        const card = $(this).closest('.my-story-card');
        const formData = new FormData();

        formData.append('StoryId', card.data('story-id'));
        formData.append('GroomName', card.find('.edit-groom-name').val());
        formData.append('BrideName', card.find('.edit-bride-name').val());
        formData.append('Description', card.find('.edit-description').val());
        formData.append('WeddingDate', card.find('.edit-wedding-date').val());
        formData.append('CityName', card.find('.edit-city-name').val());

        const mediaFile = card.find('.edit-media-input')[0].files[0];
        if (mediaFile) {
            formData.append('NewMediaFile', mediaFile);
        }

        card.css('opacity', '0.5');

        $.ajax({
            url: '/User/UpdateStoryWithMedia',
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.success) {
                    Swal.fire({ toast: true, position: 'top-end', icon: 'success', title: 'Story updated!', showConfirmButton: false, timer: 3000 });
                    $("#myStoryBtn").click(); // Reload to see changes
                } else {
                    Swal.fire('Error', response.message, 'error');
                }
            },
            error: function () {
                Swal.fire('Error', 'An unexpected error occurred.', 'error');
            },
            complete: function () {
                card.css('opacity', '1');
            }
        });
    });
});