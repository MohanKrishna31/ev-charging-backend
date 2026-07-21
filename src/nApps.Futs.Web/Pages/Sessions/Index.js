$(function () {
    var l = abp.localization.getResource('Futs');
    var createModal = new abp.ModalManager(abp.appPath + 'Sessions/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Sessions/EditModal');
    var currentFilter = 'All';

    function initializeSessionForms() {
        ['#CreateSessionForm', '#EditSessionForm'].forEach(function (selector) {
            var form = document.querySelector(selector);
            if (!form || form.dataset.sessionInitialized === 'true') {
                return;
            }
            if (window.nAppsSessionForm) {
                window.nAppsSessionForm.init(form);
                form.dataset.sessionInitialized = 'true';
            }
        });
    }

    function renderStatusBadge(status) {
        var text = l('Enum:ChargingSessionStatus.' + status);
        var cssClass = 'session-status-upcoming';

        if (status === 1) cssClass = 'session-status-preparing';
        else if (status === 2) cssClass = 'session-status-charging';
        else if (status === 3) cssClass = 'session-status-suspended';
        else if (status === 4) cssClass = 'session-status-completed';
        else if (status === 5) cssClass = 'session-status-stopped';
        else if (status === 6) cssClass = 'session-status-cancelled';
        else if (status === 7) cssClass = 'session-status-faulted';

        return '<span class="session-status-badge ' + cssClass + '"><i class="fa fa-circle"></i>' + text + '</span>';
    }

    var dataTable = $('#SessionsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[1, 'desc']],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(function (input) {
                // Map filter to enum value
                var statusValue = null;
                var filterMap = {
                    'All': null,
                    'Active': 2,      // Charging
                    'Upcoming': 0,
                    'Completed': 4
                };
                statusValue = filterMap[currentFilter] !== undefined ? filterMap[currentFilter] : null;
                return abp.ajax({
                    url: abp.appPath + 'Sessions?handler=List',
                    method: 'GET',
                    data: $.extend({}, input, { statusFilter: statusValue })
                });
            }),
            columnDefs: [
                {
                    title: l('Actions'),
                    rowAction: {
                        items: [
                            {
                                text: l('Edit'),
                                visible: abp.auth.isGranted('Futs.Sessions.Edit'),
                                action: function (data) {
                                    editModal.open({ id: data.record.id });
                                }
                            },
                            {
                                text: l('Delete'),
                                visible: abp.auth.isGranted('Futs.Sessions.Delete'),
                                confirmMessage: function (data) { return l('AreYouSure'); },
                                action: function (data) {
                                    abp.ajax({ url: abp.appPath + 'api/app/charging-session/' + data.record.id, method: 'DELETE' }).done(function () {
                                        abp.notify.success(l('DeletedSuccessfully'));
                                        dataTable.ajax.reload();
                                    });
                                }
                            }
                        ]
                    }
                },
                {
                    title: l('StartTime'),
                    data: 'startTime',
                    render: function (data) {
                        return data ? moment(data).local().format('LLL') : '-';
                    }
                },
                { title: l('StopTime'), data: 'stopTime', render: function (d) { return d ? moment(d).local().format('LLL') : '-'; } },
                { title: l('ChargerId'), data: 'chargerId' },
                { title: l('ConnectorId'), data: 'connectorId' },
                { title: l('EnergyKwh'), data: 'energyKwh' },
                { title: l('DurationSeconds'), data: 'durationSeconds' },
                { title: l('Cost'), data: 'cost' },
                { title: l('Currency'), data: 'currency' },
                {
                    title: l('Status'),
                    data: 'sessionStatus',
                    render: function (data) { return renderStatusBadge(data); }
                }
            ]
        })
    );

    // Filter button click handlers
    $('.filter-btn').on('click', function () {
        $('.filter-btn').removeClass('active');
        $(this).addClass('active');
        currentFilter = $(this).data('filter');
        dataTable.ajax.reload();
    });

    createModal.onResult(function () {
        abp.notify.success(l('CreatedSuccessfully'));
        dataTable.ajax.reload();
    });

    createModal.onOpen(function () {
        initializeSessionForms();
    });

    editModal.onResult(function () {
        abp.notify.success(l('SavedSuccessfully'));
        dataTable.ajax.reload();
    });

    editModal.onOpen(function () {
        initializeSessionForms();
    });

    $(document).on('shown.bs.modal', function () {
        initializeSessionForms();
    });

    $('#NewSessionButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });
});