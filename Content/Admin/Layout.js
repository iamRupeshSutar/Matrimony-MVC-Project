//// Debounce function to limit how often a function can be called
//function debounce(func, wait) {
//    let timeout;
//    return function () {
//        const context = this, args = arguments;
//        clearTimeout(timeout);
//        timeout = setTimeout(() => func.apply(context, args), wait);
//    };
//}

//// Notification Canvas Functions
//function toggleNotificationCanvas() {
//    const canvas = document.getElementById("notificationCanvas");
//    const isOpening = !canvas.classList.contains("active");

//    // Use requestAnimationFrame for smoother animations
//    requestAnimationFrame(() => {
//        canvas.classList.toggle("active", isOpening);

//        if (isOpening) {
//            document.addEventListener('click', closeNotificationOnClickOutside);
//        } else {
//            document.removeEventListener('click', closeNotificationOnClickOutside);
//        }
//    });
//}

//function closeNotificationOnClickOutside(event) {
//    const canvas = document.getElementById("notificationCanvas");
//    const bellIcons = document.querySelectorAll('.notification-bell, .mobile-notification-btn');

//    // Check if click is outside canvas and not on bell icons
//    const isClickOutside = !canvas.contains(event.target) &&
//        Array.from(bellIcons).every(bell => !bell.contains(event.target));

//    if (isClickOutside) {
//        requestAnimationFrame(() => {
//            canvas.classList.remove("active");
//            document.removeEventListener('click', closeNotificationOnClickOutside);
//        });
//    }
//}

//// Mobile Sidebar Functions
//function toggleMobileSidebar() {
//    const sidebar = document.querySelector('.sidebar');
//    const overlay = document.querySelector('.sidebar-overlay');
//    const isOpening = !sidebar.classList.contains('active');

//    requestAnimationFrame(() => {
//        sidebar.classList.toggle('active', isOpening);
//        overlay.classList.toggle('active', isOpening);

//        // Prevent scrolling when sidebar is open
//        document.body.style.overflow = isOpening ? 'hidden' : '';

//        // Add/remove event listener for overlay click
//        if (isOpening) {
//            overlay.addEventListener('click', toggleMobileSidebar);
//        } else {
//            overlay.removeEventListener('click', toggleMobileSidebar);
//        }
//    });
//}

//// Submenu Functions
//function toggleSubmenu(element) {
//    // Close all other submenus first
//    document.querySelectorAll('.has-submenu').forEach(item => {
//        if (item !== element) {
//            closeSubmenu(item);
//        }
//    });

//    // Toggle current submenu
//    if (element.classList.contains('open')) {
//        closeSubmenu(element);
//    } else {
//        openSubmenu(element);
//    }
//}

//function openSubmenu(element) {
//    element.classList.add('open');
//    const submenu = element.nextElementSibling;
//    if (submenu && submenu.classList.contains('submenu')) {
//        submenu.style.maxHeight = submenu.scrollHeight + 'px';
//    }
//}

//function closeSubmenu(element) {
//    element.classList.remove('open');
//    const submenu = element.nextElementSibling;
//    if (submenu && submenu.classList.contains('submenu')) {
//        submenu.style.maxHeight = null;
//    }
//}

//// Menu Item Active States
//function setActiveMenuItem() {
//    const currentPath = window.location.pathname.toLowerCase();

//    // Remove active class from all items first
//    document.querySelectorAll('.sidebar-item').forEach(item => {
//        item.classList.remove('active', 'hover-active');
//    });

//    // Find and activate matching item
//    document.querySelectorAll('.sidebar-item').forEach(item => {
//        const href = item.getAttribute('href');
//        if (href) {
//            try {
//                const url = new URL(href, window.location.origin);
//                if (window.location.pathname.toLowerCase() === url.pathname.toLowerCase()) {
//                    item.classList.add('active');

//                    // Open parent submenu if this is a submenu item
//                    const submenu = item.closest('.submenu');
//                    if (submenu) {
//                        const parentItem = submenu.previousElementSibling;
//                        if (parentItem?.classList.contains('has-submenu')) {
//                            openSubmenu(parentItem);
//                        }
//                    }
//                }
//            } catch (e) {
//                console.error('Error parsing URL:', e);
//            }
//        }
//    });
//}

//// Initialize the application
//function initializeApp() {
//    // Set active menu items
//    setActiveMenuItem();

//    // Menu item event listeners
//    document.querySelectorAll('.sidebar-item').forEach(item => {
//        // Click handler
//        item.addEventListener('click', function (e) {
//            // For non-link items, prevent default and handle in JS
//            if (this.getAttribute('href') === '#') {
//                e.preventDefault();
//            }
//            setTimeout(setActiveMenuItem, 100);
//        });

//        // Hover effects
//        item.addEventListener('mouseenter', function () {
//            if (!this.classList.contains('active')) {
//                this.classList.add('hover-active');
//            }
//            this.style.transition = 'transform 0.2s ease';
//            this.style.transform = 'translateX(5px)';
//        });

//        item.addEventListener('mouseleave', function () {
//            this.classList.remove('hover-active');
//            this.style.transform = 'translateX(0)';
//        });
//    });

//    // Initialize open submenus for active items
//    document.querySelectorAll('.submenu').forEach(submenu => {
//        if (submenu.querySelector('.sidebar-item.active')) {
//            const parentItem = submenu.previousElementSibling;
//            if (parentItem?.classList.contains('has-submenu')) {
//                openSubmenu(parentItem);
//            }
//        }
//    });

//    // Close sidebar when clicking outside on mobile
//    document.addEventListener('click', function (event) {
//        const sidebar = document.querySelector('.sidebar');
//        const mobileMenuBtn = document.querySelector('.mobile-menu-btn');
//        const notificationCanvas = document.getElementById('notificationCanvas');
//        const notificationBell = document.querySelector('.notification-bell');

//        if (window.innerWidth <= 992 && sidebar.classList.contains('active')) {
//            const isClickInside = sidebar.contains(event.target) ||
//                mobileMenuBtn.contains(event.target) ||
//                (notificationCanvas?.contains(event.target)) ||
//                (notificationBell?.contains(event.target));

//            if (!isClickInside) {
//                toggleMobileSidebar();
//            }
//        }
//    });

//    // Close submenus when clicking outside
//    document.addEventListener('click', function (event) {
//        const clickedInsideSubmenu = event.target.closest('.submenu') ||
//            event.target.closest('.has-submenu');

//        if (!clickedInsideSubmenu) {
//            document.querySelectorAll('.has-submenu.open').forEach(item => {
//                closeSubmenu(item);
//            });
//        }
//    });
//}

//// Handle window resize with debounce
//window.addEventListener('resize', debounce(function () {
//    const sidebar = document.querySelector('.sidebar');
//    const overlay = document.querySelector('.sidebar-overlay');

//    if (window.innerWidth > 992) {
//        if (sidebar.classList.contains('active')) {
//            sidebar.classList.remove('active');
//            overlay.classList.remove('active');
//            document.body.style.overflow = '';
//        }

//        // Close all submenus when switching to desktop
//        document.querySelectorAll('.has-submenu.open').forEach(item => {
//            closeSubmenu(item);
//        });
//    }
//}, 100));

//// Initialize when DOM is loaded
//document.addEventListener('DOMContentLoaded', initializeApp);

//// Store current controller/action for JavaScript
//window.currentPage = {
//    controller: '@ViewContext.RouteData.Values["controller"]',
//    action: '@ViewContext.RouteData.Values["action"]'
//};

//// jQuery version for dropdown click handling (if needed)
//if (typeof $ !== 'undefined') {
//    $(document).ready(function () {
//        $('.submenu').on('click', function (e) {
//            e.stopPropagation();
//        });
//    });
//}
//



// Debounce function to limit how often a function can be called
function debounce(func, wait) {
    let timeout;
    return function () {
        const context = this, args = arguments;
        clearTimeout(timeout);
        timeout = setTimeout(() => func.apply(context, args), wait);
    };
}

// --- Submenu Functions ---
function toggleSubmenu(element) {
    // This is the menu header (.has-submenu) that was clicked.
    const wasOpen = element.classList.contains('open');

    // First, close all other open submenus.
    document.querySelectorAll('.has-submenu.open').forEach(item => {
        if (item !== element) {
            closeSubmenu(item);
        }
    });

    // Then, toggle the one that was clicked.
    if (wasOpen) {
        closeSubmenu(element);
    } else {
        openSubmenu(element);
    }
}

function openSubmenu(element) {
    element.classList.add('open');
    const submenu = element.nextElementSibling;
    if (submenu && submenu.classList.contains('submenu')) {
        // Use requestAnimationFrame for smoother transition
        requestAnimationFrame(() => {
            submenu.style.maxHeight = submenu.scrollHeight + 'px';
        });
    }
}

function closeSubmenu(element) {
    element.classList.remove('open');
    const submenu = element.nextElementSibling;
    if (submenu && submenu.classList.contains('submenu')) {
        requestAnimationFrame(() => {
            submenu.style.maxHeight = null;
        });
    }
}

// --- Mobile Sidebar Functions ---
function toggleMobileSidebar() {
    const sidebar = document.querySelector('.sidebar');
    const overlay = document.querySelector('.sidebar-overlay');
    const isOpening = sidebar && !sidebar.classList.contains('active');

    if (sidebar && overlay) {
        requestAnimationFrame(() => {
            sidebar.classList.toggle('active', isOpening);
            overlay.classList.toggle('active', isOpening);
            document.body.style.overflow = isOpening ? 'hidden' : '';
        });
    }
}


// --- Menu Item Active State Logic ---
function setActiveMenuItem() {
    // Find any existing active items and remove the active class
    document.querySelectorAll('.sidebar-item.active').forEach(item => {
        item.classList.remove('active');
    });

    // Find the link that matches the current page URL
    let activeItem = null;
    document.querySelectorAll('.sidebar-item').forEach(item => {
        const href = item.getAttribute('href');
        if (href && href !== '#') {
            try {
                const itemPath = new URL(href, window.location.origin).pathname.toLowerCase();
                if (window.location.pathname.toLowerCase() === itemPath) {
                    activeItem = item;
                }
            } catch (e) {
                console.error("Could not parse sidebar item href:", href, e);
            }
        }
    });

    if (activeItem) {
        activeItem.classList.add('active');
        const parentSubmenu = activeItem.closest('.submenu');
        // If the active item is inside a submenu, open that submenu
        if (parentSubmenu) {
            const parentHeader = parentSubmenu.previousElementSibling;
            if (parentHeader && parentHeader.classList.contains('has-submenu')) {
                openSubmenu(parentHeader);
            }
        }
    }
}


// --- Main Application Initialization ---
function initializeApp() {
    // Set the active menu item and open its parent submenu on page load
    setActiveMenuItem();

    // --- ⭐ CORRECTED GLOBAL CLICK LISTENER ---
    // This single listener handles closing elements correctly.
    document.addEventListener('click', function (event) {
        const sidebar = document.querySelector('.sidebar');
        if (!sidebar) return;

        // --- Logic for Mobile Sidebar ---
        const mobileMenuBtn = document.querySelector('.mobile-menu-btn');
        const isClickInsideSidebar = sidebar.contains(event.target);
        const isClickOnMobileBtn = mobileMenuBtn && mobileMenuBtn.contains(event.target);
        if (window.innerWidth <= 992 && sidebar.classList.contains('active')) {
            if (!isClickInsideSidebar && !isClickOnMobileBtn) {
                toggleMobileSidebar();
            }
        }

        // --- Logic for Desktop Submenus ---
        // Let the 'toggleSubmenu' function handle clicks directly on menu headers
        if (event.target.closest('.has-submenu')) {
            return;
        }

        // If the click is outside the entire sidebar area...
        if (!isClickInsideSidebar) {
            // ...then find all open submenus.
            document.querySelectorAll('.has-submenu.open').forEach(openMenuHeader => {
                const submenu = openMenuHeader.nextElementSibling;
                // Check if this menu contains the active page link
                const hasActiveLink = submenu && submenu.querySelector('.sidebar-item.active');

                // ONLY close the menu if it's NOT the active one.
                if (!hasActiveLink) {
                    closeSubmenu(openMenuHeader);
                }
            });
        }
    });
}

// --- Event Listeners ---
// Initialize the app after the page is fully loaded
document.addEventListener('DOMContentLoaded', initializeApp);

// Handle window resizing (e.g., closing mobile menu if screen becomes large)
window.addEventListener('resize', debounce(function () {
    if (window.innerWidth > 992) {
        const sidebar = document.querySelector('.sidebar');
        if (sidebar && sidebar.classList.contains('active')) {
            toggleMobileSidebar(); // Close mobile sidebar
        }
    }
}, 100));