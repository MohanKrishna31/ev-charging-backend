(function () {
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

    function initConnectorSection(form, hiddenSelector, bodySelector, addButtonSelector) {
        var hiddenInput = form.querySelector(hiddenSelector);
        var body = form.querySelector(bodySelector);
        var addButton = form.querySelector(addButtonSelector);

        if (!hiddenInput || !body) {
            return null;
        }

        var l = abp.localization.getResource('Futs');

        var connectorTypeCount = 6; // Unknown, Type1, Type2, CCS, CHAdeMO, Tesla
        var powerTypeCount = 3; // Unknown, AC, DC
        var connectorStatusCount = 5; // Unknown, Available, Charging, Fault, OutOfService

        function createSelectHtml(className, count, enumPrefix, selected) {
            var value = selected != null ? parseInt(selected, 10) : 0;
            if (isNaN(value)) {
                value = 0;
            }
            var html = '<select class="form-select form-select-sm ' + className + '">';
            for (var i = 0; i < count; i++) {
                var text = l('Enum:' + enumPrefix + '.' + i);
                html += '<option value="' + i + '"' + (value === i ? ' selected' : '') + '>' + text + '</option>';
            }
            html += '</select>';
            return html;
        }

        function sync() {
            var rows = Array.from(body.querySelectorAll('tr'));
            var mapped = rows.map(function (row) {
                function val(selector) {
                    var el = row.querySelector(selector); return el ? el.value : null;
                }
                return {
                    connectorNo: parseInt(val('.js-connector-no')) || 0,
                    connectorType: parseInt(val('.js-connector-type')) || 0,
                    powerType: parseInt(val('.js-power-type')) || 0,
                    voltage: val('.js-voltage') ? parseInt(val('.js-voltage')) : null,
                    current: val('.js-current') ? parseInt(val('.js-current')) : null,
                    maxPower: val('.js-maxpower') ? parseInt(val('.js-maxpower')) : null,
                    tariff: val('.js-tariff') || null,
                    status: parseInt(val('.js-connector-status')) || 0
                };
            }).filter(function (item) {
                return item.connectorNo > 0;
            });
            hiddenInput.value = JSON.stringify(mapped);
        }

        function addRow(item) {
            item = item || {};
            var row = document.createElement('tr');
            row.innerHTML =
                '<td><input type="number" min="1" class="form-control form-control-sm js-connector-no" value="' + (item.connectorNo || '') + '" /></td>' +
                '<td>' + createSelectHtml('js-connector-type', connectorTypeCount, 'ConnectorType', item.connectorType) + '</td>' +
                '<td>' + createSelectHtml('js-power-type', powerTypeCount, 'PowerType', item.powerType) + '</td>' +
                '<td><input type="number" class="form-control form-control-sm js-voltage" value="' + (item.voltage || '') + '" /></td>' +
                '<td><input type="number" class="form-control form-control-sm js-current" value="' + (item.current || '') + '" /></td>' +
                '<td><input type="number" class="form-control form-control-sm js-maxpower" value="' + (item.maxPower || '') + '" /></td>' +
                '<td><input type="text" class="form-control form-control-sm js-tariff" value="' + (item.tariff || '') + '" /></td>' +
                '<td>' + createSelectHtml('js-connector-status', connectorStatusCount, 'ConnectorStatus', item.status) + '</td>' +
                '<td><button type="button" class="btn btn-sm btn-outline-danger js-remove-connector"><i class="fa fa-trash"></i></button></td>';

            var inputs = row.querySelectorAll('input, select');
            inputs.forEach(function (inp) { inp.addEventListener('input', sync); inp.addEventListener('change', sync); });

            var removeButton = row.querySelector('.js-remove-connector');
            if (removeButton) {
                removeButton.addEventListener('click', function () { row.remove(); sync(); });
            }

            body.appendChild(row);
            sync();
        }

        var items = safeParse(hiddenInput.value, []);
        if (!Array.isArray(items)) items = [];

        body.innerHTML = '';
        if (items.length === 0) {
            addRow({ connectorNo: '', connectorType: 0, powerType: 0, voltage: '', current: '', maxPower: '', tariff: '', status: 0 });
        } else {
            items.forEach(function (it) { addRow(it); });
        }

        if (addButton) {
            addButton.addEventListener('click', function () { addRow({ connectorNo: '', connectorType: 0, powerType: 0, voltage: '', current: '', maxPower: '', tariff: '', status: 0 }); });
        }

        return sync;
    }

    

    function initConnectorInline(form, hiddenSelector, inlineBodySelector, addInlineButtonSelector) {
        var hiddenInput = form.querySelector(hiddenSelector);
        var inlineBody = form.querySelector(inlineBodySelector);
        var addInlineButton = form.querySelector(addInlineButtonSelector);

        if (!hiddenInput || !inlineBody) return null;

        var l = abp.localization.getResource('Futs');

        function createSelectHtml(className, count, enumPrefix, selected) {
            var value = selected != null ? parseInt(selected, 10) : 0;
            if (isNaN(value)) {
                value = 0;
            }
            var html = '<select class="form-select form-select-sm ' + className + '">';
            for (var i = 0; i < count; i++) {
                var text = l('Enum:' + enumPrefix + '.' + i);
                html += '<option value="' + i + '"' + (value === i ? ' selected' : '') + '>' + text + '</option>';
            }
            html += '</select>';
            return html;
        }

        function addRowInline(item) {
            item = item || {};
            var row = document.createElement('tr');
            row.innerHTML =
                '<td><input type="number" min="1" class="form-control form-control-sm js-connector-no" value="' + (item.connectorNo || '') + '" /></td>' +
                '<td>' + createSelectHtml('js-connector-type', 6, 'ConnectorType', item.connectorType) + '</td>' +
                '<td>' + createSelectHtml('js-power-type', 3, 'PowerType', item.powerType) + '</td>' +
                '<td><input type="number" class="form-control form-control-sm js-voltage" value="' + (item.voltage || '') + '" /></td>' +
                '<td><input type="number" class="form-control form-control-sm js-current" value="' + (item.current || '') + '" /></td>' +
                '<td><input type="number" class="form-control form-control-sm js-maxpower" value="' + (item.maxPower || '') + '" /></td>' +
                '<td><input type="text" class="form-control form-control-sm js-tariff" value="' + (item.tariff || '') + '" maxlength="128" /></td>' +
                '<td>' + createSelectHtml('js-connector-status', 5, 'ConnectorStatus', item.status) + '</td>' +
                '<td><button type="button" class="btn btn-sm btn-outline-danger js-remove-connector"><i class="fa fa-trash"></i></button></td>';

            var inputs = row.querySelectorAll('input, select');
            inputs.forEach(function (inp) { inp.addEventListener('input', validateConnectors); inp.addEventListener('change', validateConnectors); });
            var removeButton = row.querySelector('.js-remove-connector');
            if (removeButton) removeButton.addEventListener('click', function () { row.remove(); validateConnectors(); });

            inlineBody.appendChild(row);
            validateConnectors();
        }

        function populateInline() {
            inlineBody.innerHTML = '';
            var items = safeParse(hiddenInput.value, []);
            if (!Array.isArray(items) || items.length === 0) items = [{ connectorNo: '', connectorType: 0, powerType: 0, voltage: '', current: '', maxPower: '', tariff: '', status: 0 }];
            items.forEach(function (it) { addRowInline(it); });
        }

        function syncInline() {
            var rows = Array.from(inlineBody.querySelectorAll('tr'));
            var mapped = rows.map(function (row) {
                function val(selector) { var el = row.querySelector(selector); return el ? el.value : null; }
                return {
                    connectorNo: parseInt(val('.js-connector-no')) || 0,
                    connectorType: parseInt(val('.js-connector-type')) || 0,
                    powerType: parseInt(val('.js-power-type')) || 0,
                    voltage: val('.js-voltage') ? parseInt(val('.js-voltage')) : null,
                    current: val('.js-current') ? parseInt(val('.js-current')) : null,
                    maxPower: val('.js-maxpower') ? parseFloat(val('.js-maxpower')) : null,
                    tariff: val('.js-tariff') || null,
                    status: parseInt(val('.js-connector-status')) || 0
                };
            }).filter(function (item) { return item.connectorNo > 0; });
            hiddenInput.value = JSON.stringify(mapped);
        }

        function validateConnectors() {
            var rows = Array.from(inlineBody.querySelectorAll('tr'));
            var seen = {};
            var valid = true;
            var alerts = [];
            rows.forEach(function (row, idx) {
                row.querySelectorAll('.is-invalid').forEach(function (el) { el.classList.remove('is-invalid'); });
                var noEl = row.querySelector('.js-connector-no');
                var voltageEl = row.querySelector('.js-voltage');
                var currentEl = row.querySelector('.js-current');
                var maxPowerEl = row.querySelector('.js-maxpower');
                var tariffEl = row.querySelector('.js-tariff');

                var typeEl = row.querySelector('.js-connector-type');
                var powerTypeEl = row.querySelector('.js-power-type');
                var statusEl = row.querySelector('.js-connector-status');
                var typeValue = typeEl ? parseInt(typeEl.value) : 0;
                var powerTypeValue = powerTypeEl ? parseInt(powerTypeEl.value) : 0;
                var statusValue = statusEl ? parseInt(statusEl.value) : 0;
                var no = noEl && noEl.value ? parseInt(noEl.value) : 0;
                var voltage = voltageEl && voltageEl.value ? parseInt(voltageEl.value) : null;
                var current = currentEl && currentEl.value ? parseInt(currentEl.value) : null;
                var maxPower = maxPowerEl && maxPowerEl.value ? parseFloat(maxPowerEl.value) : null;
                var tariffValue = tariffEl ? tariffEl.value : '';

                var touched = (noEl && noEl.value && noEl.value.trim() !== '') ||
                    (voltageEl && voltageEl.value && voltageEl.value.trim() !== '') ||
                    (currentEl && currentEl.value && currentEl.value.trim() !== '') ||
                    (maxPowerEl && maxPowerEl.value && maxPowerEl.value.trim() !== '') ||
                    (tariffValue && tariffValue.trim() !== '') ||
                    typeValue > 0 ||
                    powerTypeValue > 0 ||
                    statusValue > 0;

                if (!touched) {
                    return;
                }

                if (!no || no <= 0) { valid = false; noEl.classList.add('is-invalid'); alerts.push('ConnectorNo must be > 0'); }
                if (seen[no]) { valid = false; noEl.classList.add('is-invalid'); alerts.push('Duplicate ConnectorNo: ' + no); }
                seen[no] = true;

                if (voltage !== null && (voltage < 0 || voltage > 1500)) { valid = false; voltageEl.classList.add('is-invalid'); alerts.push('Voltage out of range (0-1500)'); }

                if (current !== null && (current < 0 || current > 1000)) { valid = false; currentEl.classList.add('is-invalid'); alerts.push('Current out of range (0-1000)'); }

                if (maxPower !== null && (maxPower < 0 || maxPower > 500)) { valid = false; maxPowerEl.classList.add('is-invalid'); alerts.push('MaxPower out of range (0-500)'); }

                if (tariffEl && tariffValue && tariffValue.length > 128) { valid = false; tariffEl.classList.add('is-invalid'); alerts.push('Tariff too long'); }
            });

            // show a small alert at top of form
            var existing = form.querySelector('.js-connectors-validation-alert');
            if (existing) existing.remove();
            // Always sync hidden input, even if invalid, so server sees current state
            syncInline();
            if (!valid) {
                var div = document.createElement('div');
                div.className = 'alert alert-danger js-connectors-validation-alert';
                div.innerHTML = '<strong>Connectors validation failed:</strong><br/>' + Array.from(new Set(alerts)).join('<br/>');
                form.insertBefore(div, form.firstChild);
            }

            return valid;
        }

        if (addInlineButton) {
            addInlineButton.addEventListener('click', function () {
                addRowInline({ connectorNo: '', connectorType: 0, powerType: 0, voltage: '', current: '', maxPower: '', tariff: '', status: 0 });
            });
        }

        // Always populate inline rows on init
        populateInline();

        return validateConnectors;
    }

    function init(formSelectorOrElement) {
        var form = typeof formSelectorOrElement === 'string'
            ? document.querySelector(formSelectorOrElement)
            : formSelectorOrElement;

        if (!form) {
            return;
        }

        var connectorsInlineValidate = initConnectorInline(form, '.js-connectors-json', '.js-connectors-inline-body', '.js-add-connector-inline-row');
        var otherInfoSync = initJsonSection(form, '.js-other-info-json', '.js-other-info-body', '.js-add-other-info-row');

        var stepTabContainer = form.querySelector('[data-station-tabs]');
        if (stepTabContainer) {
            var stepButtons = Array.from(stepTabContainer.querySelectorAll('.station-step-btn'));
            var stepPanes = Array.from(form.querySelectorAll('.station-step-pane'));

            function activateStep(targetId) {
                stepButtons.forEach(function (button) {
                    var isActive = button.getAttribute('data-target') === targetId;
                    button.classList.toggle('is-active', isActive);
                });

                stepPanes.forEach(function (pane) {
                    pane.classList.toggle('is-active', pane.id === targetId);
                });
            }

            stepButtons.forEach(function (button) {
                button.addEventListener('click', function () {
                    var targetId = button.getAttribute('data-target') || '';
                    if (targetId) {
                        activateStep(targetId);
                    }
                });
            });
        }

        function syncAll() {
            if (typeof connectorsInlineValidate === 'function') connectorsInlineValidate();
            if (typeof otherInfoSync === 'function') otherInfoSync();
        }

        var saveButtons = Array.from(form.querySelectorAll('[data-bb-action="save"]'));
        saveButtons.forEach(function (button) {
            if (button.dataset.chargerSubmitBound === 'true') return;
            button.dataset.chargerSubmitBound = 'true';
            button.addEventListener('click', function (event) {
                event.preventDefault();
                event.stopPropagation();
                syncAll();
                if (typeof connectorsInlineValidate === 'function' && !connectorsInlineValidate()) {
                    return;
                }
                if (form.checkValidity && !form.checkValidity()) return;
                if (typeof form.requestSubmit === 'function') form.requestSubmit(); else form.submit();
            });
        });

        form.addEventListener('submit', function (event) {
            syncAll();
            if (typeof connectorsInlineValidate === 'function' && !connectorsInlineValidate()) {
                event.preventDefault();
            }
        });
    }

    window.nAppsChargerForm = { init: init };
})();
