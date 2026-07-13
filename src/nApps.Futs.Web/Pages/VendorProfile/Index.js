(function () {
    // -----------------------------------------------------
    // Dynamic Table Logic
    // -----------------------------------------------------
    const hiddenInput = document.getElementById('AdditionalInfoJson');
    const tableBody = document.getElementById('additional-info-body');
    const addRowButton = document.getElementById('AddAdditionalInfoRowButton');
    const form = document.getElementById('VendorProfileForm');

    if (!hiddenInput || !tableBody || !addRowButton || !form) {
        return;
    }

    function safeParseJson(json) {
        if (!json || !json.trim()) return [];
        try {
            const parsed = JSON.parse(json);
            return Array.isArray(parsed) ? parsed : [];
        } catch { return []; }
    }

    function addRow(key, value) {
        const row = document.createElement('tr');

        row.innerHTML =
            '<td style="padding-right: 1rem;"><input type="text" class="form-control ev-dynamic-input additional-info-key" placeholder="e.g. CCS2 (DC Fast)" value="" /></td>' +
            '<td style="padding-right: 1rem;"><input type="text" class="form-control ev-dynamic-input additional-info-value" placeholder="₹ 25 /kWh" value="" /></td>' +
            '<td class="text-end" style="width: 50px;"><button type="button" class="btn btn-sm text-danger remove-additional-row" title="Remove"><i class="fa fa-trash"></i></button></td>';

        const keyInput = row.querySelector('.additional-info-key');
        const valueInput = row.querySelector('.additional-info-value');
        const removeButton = row.querySelector('.remove-additional-row');

        if (keyInput) keyInput.value = key || '';
        if (valueInput) valueInput.value = value || '';

        if (removeButton) {
            removeButton.addEventListener('click', function () {
                row.remove();
            });
        }

        tableBody.appendChild(row);
    }

    const existingItems = safeParseJson(hiddenInput.value);
    if (existingItems.length > 0) {
        existingItems.forEach(item => addRow(item.key, item.value));
    } else {
        addRow('', '');
    }

    addRowButton.addEventListener('click', () => addRow('', ''));

    form.addEventListener('submit', function () {
        const rows = Array.from(tableBody.querySelectorAll('tr'));
        const items = rows
            .map(row => {
                const keyInput = row.querySelector('.additional-info-key');
                const valueInput = row.querySelector('.additional-info-value');
                return {
                    key: keyInput ? keyInput.value.trim() : '',
                    value: valueInput ? valueInput.value.trim() : ''
                };
            })
            .filter(item => item.key.length > 0 || item.value.length > 0);

        hiddenInput.value = JSON.stringify(items);
    });
})();