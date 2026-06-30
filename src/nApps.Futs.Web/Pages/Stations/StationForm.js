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

    function buildDefaultHours() {
        var days = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];
        return days.map(function (day) {
            return { day: day, isOpen: day !== 'Sunday', start: '09:00', end: '18:00' };
        });
    }

    function init(formSelectorOrElement) {
        var form = typeof formSelectorOrElement === 'string'
            ? document.querySelector(formSelectorOrElement)
            : formSelectorOrElement;

        if (!form) {
            return;
        }

        var businessHoursInput = form.querySelector('.js-business-hours-json');
        var facilitiesInput = form.querySelector('.js-facilities-json');
        var hoursContainer = form.querySelector('.js-business-hours-container');
        var facilitiesCatalog = form.querySelector('.js-facilities-catalog');
        var selectedFacilities = form.querySelector('.js-selected-facilities');
        var customFacilityInput = form.querySelector('.js-custom-facility-text');
        var addCustomFacilityButton = form.querySelector('.js-add-custom-facility');
        var otherInfoInput = form.querySelector('.js-other-info-json');
        var otherInfoBody = form.querySelector('.js-other-info-body');
        var addOtherInfoButton = form.querySelector('.js-add-other-info-row');
        var uploadInput = form.querySelector('.js-upload-images-input');
        var uploadPreview = form.querySelector('.js-upload-image-preview');

        if (!businessHoursInput || !facilitiesInput || !hoursContainer || !facilitiesCatalog || !selectedFacilities) {
            return;
        }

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

        var hours = safeParse(businessHoursInput.value, buildDefaultHours());
        if (!Array.isArray(hours) || hours.length !== 7) {
            hours = buildDefaultHours();
        }

        function syncBusinessHoursInput() {
            if (businessHoursInput) {
                businessHoursInput.value = JSON.stringify(hours);
            }
        }

        function renderHours() {
            hoursContainer.innerHTML = '';

            hours.forEach(function (item, index) {
                var row = document.createElement('div');
                row.className = 'station-hours-row' + (item.isOpen ? '' : ' is-closed');
                row.innerHTML =
                    '<div class="station-hours-day">' + item.day + '</div>' +
                    '<div><input type="checkbox" class="form-check-input js-hour-open" ' + (item.isOpen ? 'checked' : '') + ' /></div>' +
                    '<div><input type="time" class="form-control form-control-sm js-hour-start" value="' + (item.start || '') + '" /></div>' +
                    '<div><input type="time" class="form-control form-control-sm js-hour-end" value="' + (item.end || '') + '" /></div>';

                var openToggle = row.querySelector('.js-hour-open');
                var startInput = row.querySelector('.js-hour-start');
                var endInput = row.querySelector('.js-hour-end');

                function refreshOpenState() {
                    var isOpen = !!openToggle.checked;
                    row.classList.toggle('is-closed', !isOpen);
                    startInput.disabled = !isOpen;
                    endInput.disabled = !isOpen;
                }

                openToggle.addEventListener('change', function () {
                    item.isOpen = !!openToggle.checked;
                    refreshOpenState();
                    syncBusinessHoursInput();
                });

                startInput.addEventListener('change', function () {
                    item.start = startInput.value;
                    syncBusinessHoursInput();
                });

                endInput.addEventListener('change', function () {
                    item.end = endInput.value;
                    syncBusinessHoursInput();
                });

                refreshOpenState();
                hoursContainer.appendChild(row);
            });
        }

        var selected = safeParse(facilitiesInput.value, []);
        if (!Array.isArray(selected)) {
            selected = [];
        }

        function normalizeFacility(item) {
            return {
                key: item.key || (item.label || '').toLowerCase().replace(/\s+/g, '-'),
                label: item.label || item.key || '',
                icon: item.icon || 'fa-tag'
            };
        }

        function isSelected(key) {
            return selected.some(function (x) { return x.key === key; });
        }

        function syncFacilitiesInput() {
            if (facilitiesInput) {
                facilitiesInput.value = JSON.stringify(selected);
            }
        }

        function renderSelectedFacilities() {
            selectedFacilities.innerHTML = '';

            selected.forEach(function (facility) {
                var tag = document.createElement('span');
                tag.className = 'station-selected-tag';
                tag.innerHTML = '<i class="fa ' + facility.icon + '"></i> ' + facility.label;
                selectedFacilities.appendChild(tag);
            });

            facilitiesCatalog.querySelectorAll('.station-facility-chip').forEach(function (chip) {
                var key = chip.getAttribute('data-key') || '';
                chip.classList.toggle('selected', isSelected(key));
            });
        }

        function toggleFacility(key, label, icon) {
            if (isSelected(key)) {
                selected = selected.filter(function (x) { return x.key !== key; });
            } else {
                selected.push(normalizeFacility({ key: key, label: label, icon: icon }));
            }

            renderSelectedFacilities();
            syncFacilitiesInput();
        }

        facilitiesCatalog.querySelectorAll('.station-facility-chip').forEach(function (chip) {
            chip.addEventListener('click', function () {
                var key = chip.getAttribute('data-key') || '';
                var label = chip.getAttribute('data-label') || key;
                var icon = chip.getAttribute('data-icon') || 'fa-tag';
                toggleFacility(key, label, icon);
            });
        });

        if (addCustomFacilityButton && customFacilityInput) {
            addCustomFacilityButton.addEventListener('click', function () {
                var value = customFacilityInput.value.trim();
                if (!value) {
                    return;
                }

                var key = value.toLowerCase().replace(/\s+/g, '-');
                if (!isSelected(key)) {
                    selected.push(normalizeFacility({ key: key, label: value, icon: 'fa-tag' }));
                }

                customFacilityInput.value = '';
                renderSelectedFacilities();
                syncFacilitiesInput();
            });
        }

        if (uploadInput && uploadPreview) {
            uploadInput.addEventListener('change', function () {
                uploadPreview.innerHTML = '';
                Array.from(uploadInput.files || []).forEach(function (file) {
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        var card = document.createElement('div');
                        card.className = 'station-image-card';
                        card.innerHTML =
                            '<img src="' + e.target.result + '" alt="' + file.name + '" />' +
                            '<div class="station-image-caption" title="' + file.name + '">' + file.name + '</div>';
                        uploadPreview.appendChild(card);
                    };
                    reader.readAsDataURL(file);
                });
            });
        }

        var otherInfos = safeParse(otherInfoInput ? otherInfoInput.value : '', []);
        if (!Array.isArray(otherInfos)) {
            otherInfos = [];
        }

        function syncOtherInfoInput() {
            if (!otherInfoInput || !otherInfoBody) {
                return;
            }

            var rows = Array.from(otherInfoBody.querySelectorAll('tr'));
            var mapped = rows
                .map(function (row) {
                    var keyInput = row.querySelector('.js-other-info-key');
                    var valueInput = row.querySelector('.js-other-info-value');

                    return {
                        key: keyInput ? keyInput.value.trim() : '',
                        value: valueInput ? valueInput.value.trim() : ''
                    };
                })
                .filter(function (item) {
                    return item.key.length > 0 || item.value.length > 0;
                });

            otherInfoInput.value = JSON.stringify(mapped);
        }

        function addOtherInfoRow(key, value) {
            if (!otherInfoBody) {
                return;
            }

            var row = document.createElement('tr');
            row.innerHTML =
                '<td><input type="text" class="form-control form-control-sm js-other-info-key" value="" /></td>' +
                '<td><input type="text" class="form-control form-control-sm js-other-info-value" value="" /></td>' +
                '<td><button type="button" class="btn btn-sm btn-outline-danger js-remove-other-info"><i class="fa fa-trash"></i></button></td>';

            var keyInput = row.querySelector('.js-other-info-key');
            var valueInput = row.querySelector('.js-other-info-value');
            var removeButton = row.querySelector('.js-remove-other-info');

            if (keyInput) {
                keyInput.value = key || '';
            }

            if (valueInput) {
                valueInput.value = value || '';
            }

            if (removeButton) {
                removeButton.addEventListener('click', function () {
                    row.remove();
                    syncOtherInfoInput();
                });
            }

            if (keyInput) {
                keyInput.addEventListener('input', syncOtherInfoInput);
            }

            if (valueInput) {
                valueInput.addEventListener('input', syncOtherInfoInput);
            }

            otherInfoBody.appendChild(row);
            syncOtherInfoInput();
        }

        if (otherInfoBody) {
            otherInfoBody.innerHTML = '';

            if (otherInfos.length === 0) {
                addOtherInfoRow('', '');
            } else {
                otherInfos.forEach(function (item) {
                    addOtherInfoRow(item.key || '', item.value || '');
                });
            }
        }

        if (addOtherInfoButton) {
            addOtherInfoButton.addEventListener('click', function () {
                addOtherInfoRow('', '');
                syncOtherInfoInput();
            });
        }

        var saveButtons = Array.from(form.querySelectorAll('[data-bb-action="save"]'));
        saveButtons.forEach(function (button) {
            if (button.dataset.stationSubmitBound === 'true') {
                return;
            }

            button.dataset.stationSubmitBound = 'true';
            button.addEventListener('click', function (event) {
                event.preventDefault();
                event.stopPropagation();

                syncBusinessHoursInput();
                syncFacilitiesInput();
                syncOtherInfoInput();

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

        form.addEventListener('submit', function () {
            syncBusinessHoursInput();
            syncFacilitiesInput();
            syncOtherInfoInput();
        });

        hours = hours.map(normalizeHourItem);
        selected = selected.map(normalizeFacility);

        function normalizeHourItem(item) {
            return {
                day: item.day || 'Monday',
                isOpen: !!item.isOpen,
                start: item.start || '09:00',
                end: item.end || '18:00'
            };
        }

        renderHours();
        renderSelectedFacilities();
        syncBusinessHoursInput();
        syncFacilitiesInput();
        syncOtherInfoInput();
    }

    window.nAppsStationForm = {
        init: init,
        summarizeBusinessHours: function (value) {
            var items = safeParse(value, []);
            if (!Array.isArray(items) || items.length === 0) {
                return '-';
            }

            var openDays = items.filter(function (x) { return x.isOpen; });
            return openDays.length + '/7 open';
        },
        summarizeFacilities: function (value) {
            var items = safeParse(value, []);
            if (!Array.isArray(items) || items.length === 0) {
                return '-';
            }

            var labels = items.map(function (x) { return x.label || x.key || ''; }).filter(Boolean);
            if (labels.length <= 2) {
                return labels.join(', ');
            }

            return labels.slice(0, 2).join(', ') + ' +' + (labels.length - 2);
        },
        summarizeOtherInfoCount: function (value) {
            var items = safeParse(value, []);
            if (!Array.isArray(items) || items.length === 0) {
                return 0;
            }

            return items.filter(function (x) {
                var key = (x && x.key ? String(x.key) : '').trim();
                var val = (x && x.value ? String(x.value) : '').trim();
                return key.length > 0 || val.length > 0;
            }).length;
        }
    };
})();
