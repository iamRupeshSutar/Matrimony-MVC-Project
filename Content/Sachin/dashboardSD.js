document.addEventListener('DOMContentLoaded', () => {
    // Get references to the activity cards container and scroll buttons

    // Optional: Recalculate button visibility on window resize
    // This ensures buttons are correctly shown/hidden if layout changes
    window.addEventListener('resize', updateScrollButtonVisibility);

    // --- User Status and Conditional Features ---

    // userStatus: 0 for unpaid, > 0 for premium
    let userStatus = 2; // Default to unpaid. You can change this value for testing.

    const advertisementSection = document.getElementById('advertisement-section');
    const improveProfileSection = document.getElementById('improve-profile-section');
    const upgradeAdRightSection = document.getElementById('upgrade-ad-right-section');
    const premiumBenefitsSection = document.getElementById('premium-benefits-section');
    const premiumLockIcon = document.getElementById('premium-lock-icon');

    const allUserImages = document.querySelectorAll('[data-user-image="other"]');
    const lockedMatchCards = document.querySelectorAll('.locked-match-card-SD');

    /**
     * Applies features based on the user's status (paid or unpaid).
     * This function controls the visibility of ads/upgrade prompts and image blurring.
     */
    const applyUserFeatures = () => {
        if (userStatus === 0) {
            // Unpaid User: Show ads/upgrade prompts, blur other users' images, lock premium benefits
            if (advertisementSection) {
                advertisementSection.classList.remove('hidden-by-js');
            }
            if (improveProfileSection) {
                improveProfileSection.classList.remove('hidden-by-js');
            }
            if (upgradeAdRightSection) {
                upgradeAdRightSection.classList.remove('hidden-by-js');
            }

            //allUserImages.forEach(image => {
            //    image.classList.add('blurred-image');
            //});

            // Handle locked premium benefits section for unpaid users
            if (premiumBenefitsSection) {
                premiumBenefitsSection.classList.remove('hidden-by-js');
                if (premiumLockIcon) {
                    premiumLockIcon.classList.remove('hidden-by-js');
                }
                lockedMatchCards.forEach(card => {
                    const image = card.querySelector('.locked-match-image-placeholder-SD');
                    const actionsDiv = card.querySelector('.locked-actions-SD');
                    //if (image) {
                    //    image.classList.add('blurred-image');
                    //}
                    if (actionsDiv) {
                        actionsDiv.classList.remove('unlocked-buttons');
                    }
                });
            }

        } else {
            // Premium User: Hide ads/upgrade prompts, unblur all images, unlock premium benefits
            if (advertisementSection) {
                advertisementSection.classList.add('hidden-by-js');
            }
            if (improveProfileSection) {
                improveProfileSection.classList.add('hidden-by-js');
            }
            if (upgradeAdRightSection) {
                upgradeAdRightSection.classList.add('hidden-by-js');
            }

            //allUserImages.forEach(image => {
            //    image.classList.remove('blurred-image');
            //});

            // Handle unlocked premium benefits section for premium users
            if (premiumBenefitsSection) {
                premiumBenefitsSection.classList.remove('hidden-by-js'); // Keep section visible but content unlocked
                if (premiumLockIcon) {
                    premiumLockIcon.classList.add('hidden-by-js');
                }
                lockedMatchCards.forEach(card => {
                    const image = card.querySelector('.locked-match-image-placeholder-SD');
                    const actionsDiv = card.querySelector('.locked-actions-SD');
                    if (image) {
                        image.classList.remove('blurred-image');
                    }
                    if (actionsDiv) {
                        actionsDiv.classList.add('unlocked-buttons');
                    }
                });
            }
        }
    };

    // Apply features on initial load
    applyUserFeatures();

    // Example of how you might change userStatus later (e.g., after an upgrade)
    // For testing, you can uncomment and change this:
    // userStatus = 1; // Simulate a premium user
    // applyUserFeatures(); // Re-apply features based on new status

    // --- Tab Switching Logic ---
    const tabButtons = document.querySelectorAll('.tab-btn-SD');
    const tabContents = document.querySelectorAll('.tab-content-SD');

    tabButtons.forEach(button => {
        button.addEventListener('click', () => {
            // Remove active class from all buttons and content
            tabButtons.forEach(btn => btn.classList.remove('active-tab-SD'));
            tabContents.forEach(content => content.classList.remove('active-content-SD'));

            // Add active class to clicked button
            button.classList.add('active-tab-SD');

            // Show corresponding content
            const targetTab = button.dataset.tab;
            const contentToShow = document.getElementById(`${targetTab}-content`);
            if (contentToShow) {
                contentToShow.classList.add('active-content-SD');
            }
        });
    });
});
