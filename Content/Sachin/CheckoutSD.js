//document.addEventListener('DOMContentLoaded', () => {
//    const payButton = document.getElementById('pay-button');
//    const termsCheckbox = document.getElementById('terms-agree');
//    const successOverlay = document.getElementById('success-overlay'); // New: Select the overlay
//    const successModal = document.getElementById('success-modal');     // New: Select the modal
//    const successModalProgressBar = successModal.querySelector('.success-modal-progress-barSD'); // New: Select progress bar within modal

//    // --- Button State based on Terms Checkbox ---
//    const updatePayButtonState = () => {
//        payButton.disabled = !termsCheckbox.checked;
//    };

//    termsCheckbox.addEventListener('change', updatePayButtonState);

//    // Initial check on page load
//    updatePayButtonState();

//    // --- Function to Show Success Modal ---
//    const showSuccessModal = (title, description, duration = 4000) => {
//        const modalTitle = successModal.querySelector('.success-modal-titleSD');
//        const modalDescription = successModal.querySelector('.success-modal-descriptionSD');

//        modalTitle.textContent = title;
//        modalDescription.textContent = description;

//        successOverlay.classList.remove('hidden'); // Show overlay
//        successOverlay.classList.add('show-overlay'); // Trigger overlay fade-in

//        // Reset and start progress bar animation
//        successModalProgressBar.style.animation = 'none'; // Clear any previous animation
//        void successModalProgressBar.offsetWidth; // Trigger reflow to restart animation
//        successModalProgressBar.style.animation = `shrinkProgressBar ${duration / 1000}s linear forwards`;

//        setTimeout(() => {
//            successOverlay.classList.remove('show-overlay'); // Trigger overlay fade-out
//            // Give time for fade-out transition before hiding completely
//            setTimeout(() => {
//                successOverlay.classList.add('hidden'); // Fully hide overlay and modal
//            }, 300); // Matches the CSS transition duration for overlay
//        }, duration);
//    };

//    // --- Button Click Event (Triggers Success Modal directly for UI demo) ---
//    payButton.addEventListener('click', (e) => {
//        e.preventDefault(); // Prevent default form submission

//        if (payButton.disabled) {
//            alert('Please agree to the Terms & Conditions and Privacy Policy to proceed.');
//            return;
//        }

//        // Simulate a successful payment
//        console.log('Simulating payment success and showing modal...');

//        // Show the success modal
//        showSuccessModal("Payment Successful!", "Your Premium Plan is now active.", 4000);

//        // Update progress indicator to "3. Confirmation"
//        const progressSpans = document.querySelectorAll('.progress-indicatorSD span');
//        if (progressSpans.length >= 5) {
//            progressSpans[4].classList.add('active');
//        }
//    });
//});