$(function () {
    var l = abp.localization.getResource('Futs');

    // Dirty flag
    var isDirty = false;
    var form = document.querySelector('#CreateSessionForm');
    if (form) {
        var inputs = form.querySelectorAll('input, textarea, select');
        inputs.forEach(function (input) {
            input.addEventListener('change', function () { isDirty = true; });
            input.addEventListener('keyup', function () { isDirty = true; });
        });
    }

    // Override cancel behavior – ensure the modal's cancel button (data-bs-dismiss) is captured
    $(document).on('click', '.modal .btn-secondary[data-bs-dismiss="modal"]', function (e) {
        if (isDirty) {
            e.preventDefault();
            abp.message.confirm(
                l('UnsavedChangesWarning'),
                function (result) {
                    if (result) {
                        abp.modal.close();
                    }
                }
            );
        }
    });

    // Reset dirty flag when modal opens
    $(document).on('shown.bs.modal', function () {
        isDirty = false;
    });

    // Re-parse validation for dynamic content
    $(document).on('shown.bs.modal', function () {
        var forms = $(this).find('form');
        forms.each(function () {
            $(this).removeData('validator');
            $(this).removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse(this);
        });
    });
});