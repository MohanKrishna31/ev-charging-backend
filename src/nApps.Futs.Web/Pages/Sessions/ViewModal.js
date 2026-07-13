$(function () {
    var l = abp.localization.getResource('Futs');

    window.nAppsFutsSessionsView = {
        load: function (container, id) {
            abp.ajax({
                url: abp.appPath + 'api/app/charging-session/' + id,
                method: 'GET'
            }).done(function (result) {
                $(container).find('.modal-body').html('<pre>' + JSON.stringify(result, null, 2) + '</pre>');
            });
        }
    };
});
