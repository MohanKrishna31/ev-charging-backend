(function () {
    const hiddenInput = document.getElementById('AdditionalInfoJson');
    const tableBody = document.getElementById('additional-info-body');
    const addRowButton = document.getElementById('AddAdditionalInfoRowButton');
    const form = document.getElementById('VendorProfileForm');
    const removeText = tableBody ? (tableBody.getAttribute('data-remove-text') || 'Remove') : 'Remove';

    if (!hiddenInput || !tableBody || !addRowButton || !form) {
        return;
    }

    function safeParseJson(json) {
        if (!json || !json.trim()) {
            return [];
        }

        try {
            const parsed = JSON.parse(json);
            return Array.isArray(parsed) ? parsed : [];
        } catch {
            return [];
        }
    }

    function addRow(key, value) {
        const row = document.createElement('tr');
        row.innerHTML =
            '<td><input type="text" class="form-control additional-info-key" value="" /></td>' +
            '<td><input type="text" class="form-control additional-info-value" value="" /></td>' +
            '<td class="text-end"><button type="button" class="btn btn-sm btn-outline-danger remove-additional-row">' + removeText + '</button></td>';

        const keyInput = row.querySelector('.additional-info-key');
        const valueInput = row.querySelector('.additional-info-value');
        const removeButton = row.querySelector('.remove-additional-row');

        if (keyInput) {
            keyInput.value = key || '';
        }

        if (valueInput) {
            valueInput.value = value || '';
        }

        if (removeButton) {
            removeButton.addEventListener('click', function () {
                row.remove();
            });
        }

        tableBody.appendChild(row);
    }

    const existingItems = safeParseJson(hiddenInput.value);
    if (existingItems.length > 0) {
        existingItems.forEach(function (item) {
            addRow(item.key, item.value);
        });
    } else {
        addRow('', '');
    }

    addRowButton.addEventListener('click', function () {
        addRow('', '');
    });

    form.addEventListener('submit', function () {
        const rows = Array.from(tableBody.querySelectorAll('tr'));
        const items = rows
            .map(function (row) {
                const keyInput = row.querySelector('.additional-info-key');
                const valueInput = row.querySelector('.additional-info-value');
                const key = keyInput ? keyInput.value.trim() : '';
                const value = valueInput ? valueInput.value.trim() : '';
                return { key: key, value: value };
            })
            .filter(function (item) {
                return item.key.length > 0 || item.value.length > 0;
            });

        hiddenInput.value = JSON.stringify(items);
    });
})();
