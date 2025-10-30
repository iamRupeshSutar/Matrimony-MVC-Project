document.addEventListener("DOMContentLoaded", function () {
    const galleryGrid = document.getElementById('galleryGrid');
    const fileInput = document.getElementById("fileInput");
    const userCodeHidden = document.getElementById("hdnUserCode");
    const addNewPhotosBtn = document.getElementById("addNewPhotosBtn");

    let photoCodeHidden = null;
    let uploadMode = "";

//    function fetchGalleryPhotos() {
//        fetch('/User/MyGalleryPage')
//            .then(res => {
//                if (!res.ok) throw new Error("Server error: " + res.status);
//                return res.json();
//            })
//            .then(data => {
//                if (!data.success && data.message) {
//                    Swal.fire("Error!", data.message, "error");
//                    return;
//                }

//                galleryGrid.innerHTML = "";

//                if (data.profilePhoto) {
//                    const profileDiv = document.createElement("div");
//                    profileDiv.className = "GZ-gallery-item";
//                    profileDiv.innerHTML = `
//    <img id="profileImage"
//        src="/Content/Assets/Media/${data.profilePhoto}"
//        style="width:100%; height:240px; object-fit:cover; object-position:top; border-radius:8px;" />
//    <input type="hidden" id="photoCode" value="${data.profilePhotoCode}" />
//    <button class="GZ-profile-photo-btn" id="selectPhotoBtn">Change Profile</button>
//`;


//                    galleryGrid.appendChild(profileDiv);

//                    setTimeout(() => {
//                        photoCodeHidden = document.getElementById("photoCode");
//                        const selectPhotoBtn = document.getElementById("selectPhotoBtn");
//                        if (selectPhotoBtn) {
//                            selectPhotoBtn.addEventListener("click", () => {
//                                uploadMode = "profile";
//                                fileInput.click();
//                            });
//                        }
//                    }, 100);
//                }

//                data.galleryPhotos.forEach(photo => {
//                    const div = document.createElement('div');
//                    div.className = "GZ-gallery-item";
//                    div.innerHTML = `
//    <img src="/Content/Assets/Media/${photo.fileName}"
//        style="width:100%; height:240px; object-fit:cover; object-position:top; border-radius:8px;" />
//    <button type="button"
//        class="GZ-delete-btn"
//        data-photocode="${photo.photoCode}">Delete</button>
//`;

//                    galleryGrid.appendChild(div);
//                });
//            })
//            .catch(err => {
//                console.error("Gallery fetch error:", err);
//                Swal.fire("Error!", "Gallery load problem.", "error");
//            });
    //    }

    function fetchGalleryPhotos() {
        fetch('/User/MyGalleryPage')
            .then(res => {
                if (!res.ok) throw new Error("Server error: " + res.status);
                return res.json();
            })
            .then(data => {
                if (!data.success && data.message) {
                    Swal.fire("Error!", data.message, "error");
                    return;
                }

                galleryGrid.innerHTML = "";

                let hasPhotos = false;

                // ✅ Check profile picture
                if (data.profilePhoto) {
                    hasPhotos = true;
                    const profileDiv = document.createElement("div");
                    profileDiv.className = "GZ-gallery-item";
                    profileDiv.innerHTML = `
                    <img id="profileImage"
                        src="/Content/Assets/Media/${data.profilePhoto}"
                        style="width:100%; height:240px; object-fit:cover; object-position:top; border-radius:8px;" />
                    <input type="hidden" id="photoCode" value="${data.profilePhotoCode}" />
                    <button class="GZ-profile-photo-btn" id="selectPhotoBtn">Change Profile</button>
                `;
                    galleryGrid.appendChild(profileDiv);

                    setTimeout(() => {
                        photoCodeHidden = document.getElementById("photoCode");
                        const selectPhotoBtn = document.getElementById("selectPhotoBtn");
                        if (selectPhotoBtn) {
                            selectPhotoBtn.addEventListener("click", () => {
                                uploadMode = "profile";
                                fileInput.click();
                            });
                        }
                    }, 100);
                }

                // ✅ Check gallery photos
                if (data.galleryPhotos && data.galleryPhotos.length > 0) {
                    hasPhotos = true;
                    data.galleryPhotos.forEach(photo => {
                        const div = document.createElement('div');
                        div.className = "GZ-gallery-item";
                        div.innerHTML = `
                        <img src="/Content/Assets/Media/${photo.fileName}"
                            style="width:100%; height:240px; object-fit:cover; object-position:top; border-radius:8px;" />
                        <button type="button"
                            class="GZ-delete-btn"
                            data-photocode="${photo.photoCode}">Delete</button>
                    `;
                        galleryGrid.appendChild(div);
                    });
                }

                // ✅ ELSE CONDITION – No Photos Case
                if (!hasPhotos) {
                    galleryGrid.innerHTML = `
                    <div class="GZ-no-photos-message">
                        <p>No photos uploaded yet.</p>
                        <p class="GZ-highlight">Complete your profile by adding photos!</p>
                    </div>
                `;
                }

            })
            .catch(err => {
                console.error("Gallery fetch error:", err);
                Swal.fire("Error!", "Gallery load problem.", "error");
            });
    }


    fetchGalleryPhotos();

    addNewPhotosBtn.addEventListener("click", function () {
        const currentPhotos = galleryGrid.querySelectorAll(".GZ-gallery-item").length;

        if (currentPhotos >= 4) {
            // ✅ Gallery upload limit
            Swal.fire({
                toast: true,
                position: 'top-end',
                icon: "warning",
                title: "Upload Limit Reached",
                text: "You can only upload a maximum of 4 photos.",
                showConfirmButton: false,
                timer: 4000,
                timerProgressBar: true
            });
            return;
        }

        uploadMode = "gallery";
        fileInput.click();
    });

    fileInput.addEventListener("change", function () {
        const currentPhotos = galleryGrid.querySelectorAll(".GZ-gallery-item").length;
        const selectedFiles = this.files;

        if (!selectedFiles.length) return;
        const allowedTypes = ["image/jpeg", "image/png"];
        for (let file of selectedFiles) {
            if (!allowedTypes.includes(file.type)) {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: "error",
                    title: "Invalid File",
                    text: "Only JPG and PNG images are allowed.",
                    showConfirmButton: false,
                    timer: 4000,
                    timerProgressBar: true
                });
                this.value = ""; // reset file input
                return; // upload stop
            }
        }


        if (uploadMode === "gallery" && (currentPhotos + selectedFiles.length) > 5) {
            Swal.fire({
                toast: true,
                position: 'top-end',
                icon: "error",
                title: "Too Many Files",
                text: `You can upload only ${5 - currentPhotos} more photo(s).`,
                showConfirmButton: false,
                timer: 4000,
                timerProgressBar: true
            });
            this.value = "";
            return;
        }

        // Now process only the first file (or you can extend for multiple files)
        const file = selectedFiles[0];
        const formData = new FormData();

        if (uploadMode === "gallery") {
            const userCode = userCodeHidden?.value;
            if (!userCode) return;

            formData.append("file", file);
            formData.append("userCode", userCode);

            fetch('/User/UploadPhoto', { method: 'POST', body: formData })
                .then(res => { if (!res.ok) throw new Error("Upload failed"); return res.json(); })
                .then(data => {
                    if (data.success) {
                        Swal.fire({ toast: true, position: 'top-end', icon: "success", title: data.message || "Photo uploaded successfully.", showConfirmButton: false, timer: 1000, timerProgressBar: true });
                        fetchGalleryPhotos();
                    } else {
                        Swal.fire({ toast: true, position: 'top-end', icon: "error", title: data.message || "Upload failed.", showConfirmButton: false, timer: 4000, timerProgressBar: true });
                    }
                })
                .catch(err => {
                    console.error("Upload error:", err);
                    Swal.fire({ toast: true, position: 'top-end', icon: "error", title: "Photo upload failed due to server issue.", showConfirmButton: false, timer: 4000, timerProgressBar: true });
                });
        }

        if (uploadMode === "profile") {
            const photoCode = photoCodeHidden?.value;
            if (!photoCode) return;

            formData.append("file", file);
            formData.append("photoCode", photoCode);

            fetch('/User/UpdateProfilePhoto', { method: 'POST', body: formData })
                .then(res => { if (!res.ok) throw new Error("Update failed"); return res.json(); })
                .then(data => {
                    if (data.success) {
                        Swal.fire({ toast: true, position: 'top-end', icon: "success", title: "Your profile photo has been updated.", showConfirmButton: false, timer: 4000, timerProgressBar: true });
                        fetchGalleryPhotos();
                    } else {
                        Swal.fire({ toast: true, position: 'top-end', icon: "error", title: data.message || "Profile update failed.", showConfirmButton: false, timer: 4000, timerProgressBar: true });
                    }
                })
                .catch(err => {
                    console.error("Profile update error:", err);
                    Swal.fire({ toast: true, position: 'top-end', icon: "error", title: "Profile photo update failed due to server issue.", showConfirmButton: false, timer: 4000, timerProgressBar: true });
                });
        }

        uploadMode = "";
    });



    document.addEventListener("click", function (e) {
        if (e.target.classList.contains("GZ-delete-btn")) {
            const photoCode = e.target.getAttribute("data-photocode");

            Swal.fire({
                title: "Are you sure?",
                text: "This photo will be deleted.",
                icon: "warning",
                showCancelButton: true,
                confirmButtonText: "Yes, delete it!",
                cancelButtonText: "Cancel"
            }).then(result => {
                if (result.isConfirmed) {
                    fetch(`/User/DeletePhoto?photocode=${photoCode}`, {
                        method: 'POST'
                    })
                        .then(res => {
                            if (!res.ok) throw new Error("Delete failed");
                            return res.json();
                        })
                        .then(data => {
                            if (data.success) {
                                Swal.fire({
                                    toast: true,
                                    position: 'top-end',
                                    icon: 'success',
                                    title: data.message || "Photo deleted successfully",
                                    showConfirmButton: false,
                                    timer: 3000,
                                    timerProgressBar: true
                                });
                                fetchGalleryPhotos(); // reload gallery
                            } else {
                                Swal.fire({
                                    toast: true,
                                    position: 'top-end',
                                    icon: 'error',
                                    title: data.message || "Deletion failed",
                                    showConfirmButton: false,
                                    timer: 3000,
                                    timerProgressBar: true
                                });
                            }
                        })
                        .catch(err => {
                            console.error("Delete error:", err);
                            Swal.fire({
                                toast: true,
                                position: 'top-end',
                                icon: 'error',
                                title: "Photo deletion failed due to server issue.",
                                showConfirmButton: false,
                                timer: 3000,
                                timerProgressBar: true
                            });
                        });
                }
            });
        }
    });
})