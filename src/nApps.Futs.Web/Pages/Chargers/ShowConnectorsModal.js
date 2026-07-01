(function () {
    var l = abp.localization.getResource('Futs');
    var baseUrl = abp.appPath + 'api/ocpp/command/';
    var pollTimerId;

    function getStatusElement() {
        return document.getElementById('OcppConnectionStatus');
    }

    function getChargePointId() {
        return getStatusElement()?.getAttribute('data-charge-point-id');
    }

    function setStatusText(status, protocol) {
        var statusElement = getStatusElement();
        if (!statusElement) {
            return;
        }
        var badge = statusElement.querySelector('span');
        if (!badge) {
            return;
        }
        badge.className = status === 'connected' ? 'badge bg-success' : 'badge bg-danger';
        badge.textContent = status === 'connected' ? l('Connected') + ' (' + protocol + ')' : l('Disconnected');
    }

    function setTextContent(id, value) {
        var element = document.getElementById(id);
        if (element) {
            element.textContent = value;
        }
    }

    function getConnectorBadgeClass(statusId) {
        switch (statusId) {
            case 1: return 'bg-primary';
            case 2: return 'bg-success';
            case 3: return 'bg-danger';
            case 4: return 'bg-warning text-dark';
            default: return 'bg-secondary';
        }
    }

    function updateConnectorRow(connector) {
        var row = document.querySelector('tr[data-connector-no="' + connector.connectorNo + '"]');
        if (!row) {
            return;
        }

        var statusBadge = row.querySelector('.connector-status-badge');
        if (statusBadge) {
            statusBadge.className = 'badge connector-status-badge ' + getConnectorBadgeClass(connector.status);
            statusBadge.textContent = l('Enum:ConnectorStatus.' + connector.status);
        }

        var voltageCell = row.querySelector('.connector-voltage');
        if (voltageCell) {
            voltageCell.textContent = connector.lastMeterVoltageV != null ? connector.lastMeterVoltageV.toFixed(0) : (connector.voltage != null ? connector.voltage.toString() : '-');
        }

        var currentCell = row.querySelector('.connector-current');
        if (currentCell) {
            currentCell.textContent = connector.lastMeterCurrentA != null ? connector.lastMeterCurrentA.toFixed(1) : (connector.current != null ? connector.current.toString() : '-');
        }

        var energyCell = row.querySelector('.connector-energy');
        if (energyCell) {
            energyCell.textContent = connector.lastMeterEnergyWh != null ? connector.lastMeterEnergyWh.toFixed(0) : '-';
        }

        var targetCell = row.querySelector('.connector-target');
        var progressCell = row.querySelector('.connector-progress');
        if (targetCell && progressCell) {
            var targetWh = connector.targetEnergyWh != null ? connector.targetEnergyWh : (connector.lastMeterEnergyWh != null ? 40000 : null);
            if (targetWh != null) {
                targetCell.textContent = (targetWh / 1000).toFixed(1) + ' kWh';
                if (connector.lastMeterEnergyWh != null) {
                    var percent = Math.round(Math.min(100, Math.max(0, (connector.lastMeterEnergyWh / targetWh) * 100)));
                    progressCell.innerHTML = '<div class="progress" style="height: 18px;"><div class="progress-bar" role="progressbar" style="width: ' + percent + '%;" aria-valuenow="' + percent + '" aria-valuemin="0" aria-valuemax="100">' + percent + '%</div></div>';
                }
                else {
                    progressCell.innerHTML = '<span class="text-muted">-</span>';
                }
            }
            else {
                targetCell.textContent = '-';
                progressCell.innerHTML = '<span class="text-muted">-</span>';
            }
        }

        var powerCell = row.querySelector('.connector-power');
        if (powerCell) {
            powerCell.textContent = connector.lastMeterPowerW != null ? (connector.lastMeterPowerW / 1000).toFixed(2) : '-';
        }
    }

    async function fetchDetails() {
        var chargePointId = getChargePointId();
        if (!chargePointId) {
            return;
        }

        try {
            var result = await abp.ajax({
                url: baseUrl + encodeURIComponent(chargePointId) + '/details',
                type: 'GET'
            });

            isConnected = result.isConnected;
            setStatusText(isConnected ? 'connected' : 'disconnected', result.protocol || 'N/A');
            setActionButtonsEnabled(isConnected);
            setTextContent('ConnectorKpiTotal', result.connectors.length);
            setTextContent('ConnectorKpiAvailable', result.connectors.filter(function (x) { return x.status === 1; }).length);
            setTextContent('ConnectorKpiCharging', result.connectors.filter(function (x) { return x.status === 2; }).length);
            setTextContent('ConnectorKpiFault', result.connectors.filter(function (x) { return x.status === 3; }).length);
            setTextContent('ConnectorKpiOutOfService', result.connectors.filter(function (x) { return x.status === 4; }).length);

            result.connectors.forEach(updateConnectorRow);
        }
        catch (error) {
            isConnected = false;
            setActionButtonsEnabled(false);
            setStatusText('disconnected', 'N/A');
        }
    }

    var isConnected = false;

    function showNotification(message, type) {
        abp.notify.info(message);
    }

    function setActionButtonsEnabled(enabled) {
        document.querySelectorAll('.request-start-transaction, .request-stop-transaction, .unlock-connector, .change-availability').forEach(function (button) {
            button.disabled = !enabled;
        });
    }

    function postCommand(path, input) {
        var chargePointId = getChargePointId();
        if (!chargePointId) {
            return Promise.reject(new Error('Charge point not found'));
        }
        return abp.ajax({
            url: baseUrl + encodeURIComponent(chargePointId) + '/' + path,
            type: 'POST',
            data: JSON.stringify(input),
            headers: {
                'Content-Type': 'application/json'
            }
        });
    }

    async function executeCommand(path, payload) {
        if (!isConnected) {
            abp.notify.warn('Charger is not connected. Connect the simulator first.');
            return;
        }
        try {
            await postCommand(path, payload);
            showNotification(l('OperationCompleted'));
            await fetchDetails();
        }
        catch (error) {
            abp.notify.error(l('OperationFailed') + ': ' + (error.message || error.statusText || 'Unknown'));
        }
    }

    function handleActionButton(button) {
        var connectorNo = parseInt(button.getAttribute('data-connector-no'));
        if (button.classList.contains('request-start-transaction')) {
            var idTag = prompt(l('IdTag') + ' [RFID001]', 'RFID001');
            if (idTag === null) {
                return;
            }
            executeCommand('request-start-transaction', { connectorNo: connectorNo, meterStartWh: 0, idTag: idTag });
            return;
        }

        if (button.classList.contains('request-stop-transaction')) {
            var txId = parseInt(prompt(l('TransactionId') + ' [1]', '1')) || 1;
            executeCommand('request-stop-transaction', { connectorNo: connectorNo, transactionId: txId, meterStopWh: 0, reason: 'Local' });
            return;
        }

        if (button.classList.contains('unlock-connector')) {
            executeCommand('unlock-connector', { connectorNo: connectorNo });
            return;
        }

        if (button.classList.contains('change-availability')) {
            var type = prompt(l('AvailabilityType') + ' [Operative]', 'Operative');
            if (type === null) {
                return;
            }
            executeCommand('change-availability', { connectorNo: connectorNo, availabilityType: type });
            return;
        }
    }

    function startPolling() {
        if (pollTimerId) {
            return;
        }
        pollTimerId = window.setInterval(fetchDetails, 5000);
    }

    function stopPolling() {
        if (pollTimerId) {
            clearInterval(pollTimerId);
            pollTimerId = undefined;
        }
    }

    document.addEventListener('click', function (event) {
        var button = event.target.closest('button');
        if (!button) {
            return;
        }

        if (button.classList.contains('request-start-transaction') ||
            button.classList.contains('request-stop-transaction') ||
            button.classList.contains('unlock-connector') ||
            button.classList.contains('change-availability')) {
            event.preventDefault();
            handleActionButton(button);
        }
    });

    document.addEventListener('shown.bs.modal', function () {
        if (getStatusElement()) {
            fetchDetails();
            startPolling();
        }
    });

    document.addEventListener('hidden.bs.modal', function () {
        if (!getStatusElement()) {
            stopPolling();
        }
    });

    // Disable buttons until we know the connection state
    setActionButtonsEnabled(false);

})();
