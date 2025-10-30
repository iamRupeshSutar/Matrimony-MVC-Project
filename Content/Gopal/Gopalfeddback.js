// ⭐ Feedback + Rating Validation
document.addEventListener("DOMContentLoaded", function () {
    const ratingStars = document.querySelectorAll(".rating-star");
    const ratingInput = document.getElementById("Rating");
    const form = document.querySelector("form");
    const feedbackTextarea = document.querySelector("textarea[name='Feedback']");

    // 🔴 Error message container (for length)
    const lengthError = document.createElement("div");
    lengthError.className = "text-danger";
    lengthError.style.display = "none";
    lengthError.innerText = "Feedback length maximum 50 characters is allowed.";
    feedbackTextarea.after(lengthError);

    let currentRating = 0;

    // ⭐ Star click logic
    ratingStars.forEach(star => {
        star.addEventListener("click", () => {
            const selectedRating = parseInt(star.getAttribute("data-rating"));
            currentRating = (selectedRating === currentRating) ? selectedRating - 1 : selectedRating;
            ratingInput.value = currentRating;

            ratingStars.forEach(s => {
                const r = parseInt(s.getAttribute("data-rating"));
                s.style.color = r <= currentRating ? "#FFD700" : "#ccc";
            });
        });
    });

    // 🚫 Stop typing after 50 chars + show red message
    feedbackTextarea.addEventListener("input", function () {
        if (this.value.length > 50) {
            this.value = this.value.slice(0, 50); // cut extra characters
        }
        lengthError.style.display = this.value.length >= 50 ? "block" : "none";
    });

    // ✅ Form submit validation
    form.addEventListener("submit", function (e) {
        // Remove old messages except lengthError
        document.querySelectorAll(".text-danger")?.forEach(el => {
            if (el !== lengthError) el.remove();
        });

        let isValid = true;

        // ⭐ Validate Rating
        if (!ratingInput.value || parseInt(ratingInput.value) === 0) {
            const error = document.createElement("div");
            error.className = "text-danger";
            error.innerText = "Please select a rating.";
            form.querySelector(".rating-container").after(error);
            isValid = false;
        }

        // ✍ Validate Feedback
        const feedback = feedbackTextarea.value.trim();
        if (!feedback) {
            const error = document.createElement("div");
            error.className = "text-danger";
            error.innerText = "Please enter your feedback.";
            feedbackTextarea.after(error);
            isValid = false;
        } else {
            if (/^\d+$/.test(feedback)) {
                const error = document.createElement("div");
                error.className = "text-danger";
                error.innerText = "Feedback cannot be only numbers.";
                feedbackTextarea.after(error);
                isValid = false;
            }
        }

        if (!isValid) {
            e.preventDefault(); // 🚫 Stop form submission
        }
    });
});


const msg = document.getElementById("feedbackMsg")?.value;

if (msg) {
    let type = "info";
    if (msg.includes("submitted")) type = "success";
    else if (msg.includes("⚠")) type = "error";

    Swal.fire({
        toast: true,
        position: 'top-end',
        icon: type,
        title: msg,
        showConfirmButton: false,
        timer: 3000,
        timerProgressBar: true
    });
}