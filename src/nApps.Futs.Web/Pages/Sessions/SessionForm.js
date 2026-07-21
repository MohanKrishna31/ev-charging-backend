(function () {
    // -------------------------------------------------------------------
    // Helper: safeParse
    // -------------------------------------------------------------------
    function safeParse(value, fallback) {
        if (!value || !value.trim()) {
            return fallback;
        }
        try {
            return JSON.parse(value);
        } catch {
            return fallback;
        }
    }

    // -------------------------------------------------------------------
    // (Placeholder) Dynamic JSON Section – kept for pattern consistency
    // -------------------------------------------------------------------
    function initJsonSection(form, hiddenSelector, bodySelector, addButtonSelector) {
        var hiddenInput = form.querySelector(hiddenSelector);
        var body = form.querySelector(bodySelector);
        var addButton = form.querySelector(addButtonSelector);

        if (!hiddenInput || !body) {
            return null;
        }

        function sync() {
            var rows = Array.from(body.querySelectorAll('tr'));
            var mapped = rows.map(function (row) {
                var keyInput = row.querySelector('.js-section-key');
                var valueInput = row.querySelector('.js-section-value');
                return {
                    key: keyInput ? keyInput.value.trim() : '',
                    value: valueInput ? valueInput.value.trim() : ''
                };
            }).filter(function (item) {
                return item.key.length > 0 || item.value.length > 0;
            });
            hiddenInput.value = JSON.stringify(mapped);
        }

        function addRow(key, value) {
            var row = document.createElement('tr');
            row.innerHTML =
                '<td><input type="text" class="form-control form-control-sm js-section-key" value="" /></td>' +
                '<td><input type="text" class="form-control form-control-sm js-section-value" value="" /></td>' +
                '<td><button type="button" class="btn btn-sm btn-outline-danger js-remove-section"><i class="fa fa-trash"></i></button></td>';

            var keyInput = row.querySelector('.js-section-key');
            var valueInput = row.querySelector('.js-section-value');
            var removeButton = row.querySelector('.js-remove-section');

            if (keyInput) {
                keyInput.value = key || '';
                keyInput.addEventListener('input', sync);
            }
            if (valueInput) {
                valueInput.value = value || '';
                valueInput.addEventListener('input', sync);
            }
            if (removeButton) {
                removeButton.addEventListener('click', function () {
                    row.remove();
                    sync();
                });
            }

            body.appendChild(row);
            sync();
        }

        var items = safeParse(hiddenInput.value, []);
        if (!Array.isArray(items)) {
            items = [];
        }

        body.innerHTML = '';
        if (items.length === 0) {
            addRow('', '');
        } else {
            items.forEach(function (item) {
                addRow(item.key || '', item.value || '');
            });
        }

        if (addButton) {
            addButton.addEventListener('click', function () {
                addRow('', '');
            });
        }

        return sync;
    }

    // -------------------------------------------------------------------
    // Main initialisation function
    // -------------------------------------------------------------------
    function init(formSelectorOrElement) {
        var form = typeof formSelectorOrElement === 'string'
            ? document.querySelector(formSelectorOrElement)
            : formSelectorOrElement;

        if (!form || form.dataset.sessionInitialized === 'true') {
            return;
        }

        form.dataset.sessionInitialized = 'true';

        // ---- Hook Save buttons ----
        var saveButtons = Array.from(form.querySelectorAll('[data-bb-action="save"]'));
        saveButtons.forEach(function (button) {
            if (button.dataset.sessionSubmitBound === 'true') {
                return;
            }
            button.dataset.sessionSubmitBound = 'true';
            button.addEventListener('click', function (event) {
                event.preventDefault();
                event.stopPropagation();

                // Sync any dynamic fields (none for sessions)

                if (form.checkValidity && !form.checkValidity()) {
                    return;
                }

                if (typeof form.requestSubmit === 'function') {
                    form.requestSubmit();
                } else {
                    form.submit();
                }
            });
        });

        // ---- Form submit sync ----
        form.addEventListener('submit', function () {
            // Sync any dynamic fields (none for sessions)
        });
    }

    // -------------------------------------------------------------------
    // Summary functions for DataTables (match pattern)
    // -------------------------------------------------------------------

    function summarizeStartTime(value) {
        if (!value) return '-';
        try {
            return moment(value).local().format('LLL');
        } catch {
            return value;
        }
    }

    function summarizeStatus(status) {
        var l = abp.localization.getResource('Futs');
        return l('Enum:ChargingSessionStatus.' + status);
    }

    function countJsonItems(value) {
        var items = safeParse(value, []);
        if (!Array.isArray(items)) {
            return 0;
        }
        return items.filter(function (x) {
            return (x && (x.key || x.label || x.value)) ? true : false;
        }).length;
    }

    // -------------------------------------------------------------------
    // Expose globally
    // -------------------------------------------------------------------
    window.nAppsSessionForm = {
        init: init,
        summarizeStartTime: summarizeStartTime,
        summarizeStatus: summarizeStatus,
        countJsonItems: countJsonItems
    };
})();