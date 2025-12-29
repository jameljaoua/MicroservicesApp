// wwwroot/admin/js/adminlte-interop.js
export function initializeAdminLTE() {
    // Initialiser AdminLTE si la bibliothèque est disponible
    if (typeof AdminLTE !== 'undefined') {
        try {
            AdminLTE.init();
            console.log("AdminLTE initialized successfully.");
        } catch (error) {
            console.error("Error initializing AdminLTE:", error);
        }
    } else {
        console.warn("AdminLTE library not found. Initializing fallback components...");
        initializeFallbackComponents();
    }
}

function initializeFallbackComponents() {
    // 1. Gestion de la Sidebar et des Scrollbars
    const SELECTOR_SIDEBAR_WRAPPER = '.sidebar-wrapper';
    const Default = {
        scrollbarTheme: 'os-theme-light',
        scrollbarAutoHide: 'leave',
        scrollbarClickScroll: true,
    };

    const sidebarWrapper = document.querySelector(SELECTOR_SIDEBAR_WRAPPER);

    // Scrollbars avec OverlayScrollbars
    if (sidebarWrapper && typeof OverlayScrollbarsGlobal !== 'undefined') {
        OverlayScrollbarsGlobal.OverlayScrollbars(sidebarWrapper, {
            scrollbars: {
                theme: Default.scrollbarTheme,
                autoHide: Default.scrollbarAutoHide,
                clickScroll: Default.scrollbarClickScroll,
            },
        });
    }

    // 2. Initialisation des dropdowns Bootstrap
    const dropdownElementList = [].slice.call(document.querySelectorAll('[data-bs-toggle="dropdown"]'));
    if (typeof bootstrap !== 'undefined') {
        dropdownElementList.map(function (dropdownToggleEl) {
            return new bootstrap.Dropdown(dropdownToggleEl);
        });
    }

    // 3. Gestion des cartes (card-collapse, card-remove)
    document.querySelectorAll('[data-lte-toggle="card-collapse"]').forEach(button => {
        button.addEventListener('click', function () {
            const card = this.closest('.card');
            if (card) {
                card.classList.toggle('collapsed-card');
            }
        });
    });

    document.querySelectorAll('[data-lte-toggle="card-remove"]').forEach(button => {
        button.addEventListener('click', function () {
            const card = this.closest('.card');
            if (card) {
                card.style.display = 'none';
            }
        });
    });

    // 4. Gestion du chat pane
    document.querySelectorAll('[data-lte-toggle="chat-pane"]').forEach(button => {
        button.addEventListener('click', function () {
            const card = this.closest('.card');
            if (card) {
                card.classList.toggle('direct-chat-contacts-open');
            }
        });
    });

    console.log("Fallback AdminLTE components initialized.");
}