/* Your Global Scripts - Floating Theme Toggle + Validation Re‑parse */
(function () {
    // -----------------------------------------------------
    // Apply Theme (sets data-theme on html, body classes, localStorage)
    // -----------------------------------------------------
    function applyTheme(theme) {
        document.documentElement.setAttribute('data-theme', theme);
        localStorage.setItem('ev-vendor-theme', theme);

        if (theme === 'dark') {
            document.body.classList.add('ev-dark-mode');
            document.body.classList.remove('ev-light-mode');
        } else {
            document.body.classList.add('ev-light-mode');
            document.body.classList.remove('ev-dark-mode');
        }

        const floatBtn = document.getElementById('ThemeToggleFloatBtn');
        const icon = floatBtn ? floatBtn.querySelector('i') : null;
        if (icon) {
            icon.className = theme === 'dark' ? 'fa fa-sun' : 'fa fa-moon';
        }
    }

    // -----------------------------------------------------
    // Create Floating Circular Button (Bottom-Right)
    // -----------------------------------------------------
    function createFloatingButton() {
        if (document.getElementById('ThemeToggleFloatBtn')) return;

        const btn = document.createElement('button');
        btn.id = 'ThemeToggleFloatBtn';
        btn.className = 'ev-theme-float-btn';
        btn.setAttribute('title', 'Toggle Light/Dark Mode');
        btn.innerHTML = '<i class="fa fa-moon"></i>';
        document.body.appendChild(btn);

        btn.addEventListener('click', function () {
            const currentTheme = document.documentElement.getAttribute('data-theme') || 'light';
            const newTheme = currentTheme === 'light' ? 'dark' : 'light';
            applyTheme(newTheme);
        });

        const savedTheme = localStorage.getItem('ev-vendor-theme') || 'dark';
        const icon = btn.querySelector('i');
        if (icon) {
            icon.className = savedTheme === 'dark' ? 'fa fa-sun' : 'fa fa-moon';
        }
    }

    // -----------------------------------------------------
    // Initialize Theme & Create Button on DOM Ready
    // -----------------------------------------------------
    const savedTheme = localStorage.getItem('ev-vendor-theme') || 'dark';
    applyTheme(savedTheme);

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', createFloatingButton);
    } else {
        createFloatingButton();
    }

    // -----------------------------------------------------
    // Re-parse Validation for Dynamically Loaded Modals
    // -----------------------------------------------------
    $(document).on('shown.bs.modal', function () {
        var forms = $(this).find('form');
        forms.each(function () {
            // Remove existing validation data
            $(this).removeData('validator');
            $(this).removeData('unobtrusiveValidation');
            // Re-parse validation attributes
            $.validator.unobtrusive.parse(this);
        });
    });

    // Also re-parse when ABP modal manager opens a modal
    $(document).on('abp.modal.shown', function () {
        var forms = $('.modal form');
        forms.each(function () {
            $(this).removeData('validator');
            $(this).removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse(this);
        });
    });
})();