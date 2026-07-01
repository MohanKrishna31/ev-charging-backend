$(function () {
    var l = abp.localization.getResource('Futs');
    var chargerService = nApps.futs.chargers.charger;
    var createModal = new abp.ModalManager(abp.appPath + 'Chargers/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Chargers/EditModal');
    var showConnectorsModal = new abp.ModalManager(abp.appPath + 'Chargers/ShowConnectorsModal');

    function initializeChargerForms() {
        ['#CreateChargerForm', '#EditChargerForm'].forEach(function (selector) {
            var form = document.querySelector(selector);
            if (!form || form.dataset.chargerInitialized === 'true') {
                return;
            }

            if (window.nAppsChargerForm) {
                window.nAppsChargerForm.init(form);
                form.dataset.chargerInitialized = 'true';
            }
        });
    }

    var dataTable = $('#ChargersTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[1, 'asc']],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(chargerService.getList),
            columnDefs: [
                {
                    title: l('Actions'),
                    rowAction: {
                        items: [
                            {
                                text: l('ShowConnectors'),
                                visible: true,
                                action: function (data) {
                                    showConnectorsModal.open({ id: data.record.id });
                                }
                            },
                            {
                                text: l('Edit'),
                                visible: abp.auth.isGranted('Futs.Chargers.Edit'),
                                action: function (data) {
                                    editModal.open({ id: data.record.id });
                                }
                            },
                            {
                                text: l('Delete'),
                                visible: abp.auth.isGranted('Futs.Chargers.Delete'),
                                confirmMessage: function (data) {
                                    return l('ChargerDeletionConfirmationMessage', data.record.chargerCode);
                                },
                                action: function (data) {
                                    chargerService.delete(data.record.id).then(function () {
                                        abp.notify.success(l('DeletedSuccessfully'));
                                        dataTable.ajax.reload();
                                    });
                                }
                            }
                        ]
                    }
                },
                { title: l('StationCode'), data: 'stationCode' },
                { title: l('StationName'), data: 'stationName' },
                { title: l('ChargerCode'), data: 'chargerCode' },
                { title: l('SerialNumber'), data: 'serialNumber' },
                { title: l('Model'), data: 'model' },
                { title: l('Manufacturer'), data: 'manufacturer' },
                { title: l('Firmware'), data: 'firmware' },
                {
                    title: l('Protocol'),
                    data: 'protocol',
                    render: function (data) {
                        return l('Enum:ChargerProtocol.' + data);
                    }
                },
                {
                    title: l('Network'),
                    data: 'network',
                    render: function (data) {
                        return l('Enum:ChargerNetwork.' + data);
                    }
                },
                {
                    title: l('Status'),
                    data: 'status',
                    render: function (data) {
                        return l('Enum:ChargerStatus.' + data);
                    }
                },
                {
                    title: l('OtherInfo'),
                    data: 'otherInfoJson',
                    render: function (data) {
                        if (!data) {
                            return '-';
                        }
                        try {
                            var items = JSON.parse(data);
                            return Array.isArray(items) ? items.length : '-';
                        } catch {
                            return '-';
                        }
                    }
                }
            ]
        })
    );

    createModal.onResult(function () {
        abp.notify.success(l('CreatedSuccessfully'));
        dataTable.ajax.reload();
    });

    createModal.onOpen(function () {
        initializeChargerForms();
    });

    editModal.onResult(function () {
        abp.notify.success(l('SavedSuccessfully'));
        dataTable.ajax.reload();
    });

    editModal.onOpen(function () {
        initializeChargerForms();
    });

    $(document).on('shown.bs.modal', function () {
        initializeChargerForms();
    });

    $('#NewChargerButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });
});
