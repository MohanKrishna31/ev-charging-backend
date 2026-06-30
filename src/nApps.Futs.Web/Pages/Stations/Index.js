$(function () {
    var l = abp.localization.getResource('Futs');
    var stationService = nApps.futs.stations.station;
    var createModal = new abp.ModalManager(abp.appPath + 'Stations/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Stations/EditModal');

    function initializeStationForms() {
        ['#CreateStationForm', '#EditStationForm'].forEach(function (selector) {
            var form = document.querySelector(selector);
            if (!form || form.dataset.stationInitialized === 'true') {
                return;
            }

            if (window.nAppsStationForm) {
                window.nAppsStationForm.init(form);
                form.dataset.stationInitialized = 'true';
            }
        });
    }

    function renderStatusBadge(status) {
        var text = l('Enum:StationStatus.' + status);
        var cssClass = 'station-status-inactive';

        if (status === 1) {
            cssClass = 'station-status-active';
        } else if (status === 2) {
            cssClass = 'station-status-maintenance';
        } else if (status === 3) {
            cssClass = 'station-status-construction';
        }

        return '<span class="station-status-badge ' + cssClass + '"><i class="fa fa-circle"></i>' + text + '</span>';
    }

    var dataTable = $('#StationsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[2, 'asc']],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(stationService.getList),
            columnDefs: [
                {
                    title: l('Actions'),
                    rowAction: {
                        items: [
                            {
                                text: l('Edit'),
                                visible: abp.auth.isGranted('Futs.Stations.Edit'),
                                action: function (data) {
                                    editModal.open({ id: data.record.id });
                                }
                            },
                            {
                                text: l('Delete'),
                                visible: abp.auth.isGranted('Futs.Stations.Delete'),
                                confirmMessage: function (data) {
                                    return l('StationDeletionConfirmationMessage', data.record.name);
                                },
                                action: function (data) {
                                    stationService.delete(data.record.id).then(function () {
                                        abp.notify.success(l('DeletedSuccessfully'));
                                        dataTable.ajax.reload();
                                    });
                                }
                            }
                        ]
                    }
                },
                {
                    title: l('StationCode'),
                    data: 'stationCode',
                    render: function (data) {
                        return '<span class="station-code-badge">' + (data || '-') + '</span>';
                    }
                },
                { title: l('Name'), data: 'name' },
                { title: l('Address'), data: 'address' },
                { title: l('Latitude'), data: 'latitude' },
                { title: l('Longitude'), data: 'longitude' },
                { title: l('ContactInfo'), data: 'contactInfo' },
                {
                    title: l('BusinessHours'),
                    data: 'businessHours',
                    render: function (data) {
                        if (!window.nAppsStationForm) {
                            return data || '-';
                        }

                        return window.nAppsStationForm.summarizeBusinessHours(data);
                    }
                },
                {
                    title: l('Facilities'),
                    data: 'facilities',
                    render: function (data) {
                        if (!window.nAppsStationForm) {
                            return data || '-';
                        }

                        return window.nAppsStationForm.summarizeFacilities(data);
                    }
                },
                {
                    title: l('OtherInfo'),
                    data: 'otherInfoJson',
                    render: function (data) {
                        if (!window.nAppsStationForm) {
                            return '-';
                        }

                        var count = window.nAppsStationForm.summarizeOtherInfoCount(data);
                        if (count === 0) {
                            return '-';
                        }

                        return '<span class="station-code-badge">' + count + ' ' + l('Attributes') + '</span>';
                    }
                },
                {
                    title: l('Status'),
                    data: 'status',
                    render: function (data) {
                        return renderStatusBadge(data);
                    }
                },
                { title: l('ImageCount'), data: 'imageCount' }
            ]
        })
    );

    createModal.onResult(function () {
        abp.notify.success(l('CreatedSuccessfully'));
        dataTable.ajax.reload();
    });

    createModal.onOpen(function () {
        initializeStationForms();
    });

    editModal.onResult(function () {
        abp.notify.success(l('SavedSuccessfully'));
        dataTable.ajax.reload();
    });

    editModal.onOpen(function () {
        initializeStationForms();
    });

    $(document).on('shown.bs.modal', function () {
        initializeStationForms();
    });

    $('#NewStationButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });
});
