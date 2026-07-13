$(function () {
    var l = abp.localization.getResource('Futs');
    var service = nApps.futs.sessions.chargingSession;

    $(document).on('click', '#CreateSessionSave', function (e) {
        e.preventDefault();

        var form = document.querySelector('#CreateSessionForm');
        var formData = new FormData(form);

        var dto = {
            chargerId: formData.get('chargerId'),
            connectorId: parseInt(formData.get('connectorId')),
            meterStartWh: parseInt(formData.get('meterStartWh')) || 0
        };

        abp.ui.setBusy($('#CreateSessionSave'));
        abp.ajax({
            url: abp.appPath + 'api/app/charging-session/start',
            method: 'POST',
            data: JSON.stringify(dto),
            contentType: 'application/json'
        }).done(function () {
            abp.notify.success(l('CreatedSuccessfully'));
            abp.modal.close();
            $('#SessionsTable').DataTable().ajax.reload();
        }).always(function () {
            abp.ui.clearBusy($('#CreateSessionSave'));
        });
    });
});
