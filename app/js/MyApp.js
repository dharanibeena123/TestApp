(function () {

    var Barcodes = {
        LoyaltyCard: /^lc/i,
        AccessCard: /^000/
    };  

  
    //$app.rules.BarcodeItems = {
    //    after: {
    //        New: function (dataView, args) {
    //            $app.input.execute({ Name: 'hello' });
    //        }
    //    }
    //}
    //
    // Product Inventory
    //  

    //$app.ifThisThenThat((app, context) =>
    //    app.if(context.page('BarcodeItems').list().barcode().field('barcode').row('barcode', context.barcode()))
    //        .then(() => app.row('barcode', context.barcode()))
    // );

    //$app.ifThisThenThat((app, context) =>
    //    app.if(context.page('BarcodeItems').list().barcode().field('barcode'))
    //        .then(() => app.notify('Please select a product to assign a barcode.'))
    //);

    //$app.ifThisThenThat(
    //    (app, context) =>
    //        app.if(context.page('BarcodeItems').editing().barcode().field('barcode'))
    //            .then(() => app.val('barcode', context.barcode()))
    //);

    //$app.ifThisThenThat(
    //    (app, context) =>
    //        app.if(context.page('BarcodeItems').reading().field('barcode').barcode())
    //            .then(() =>app.action('New'))
    //               .then(() =>app.val('barcode', context.barcode()))
    //               .then(() => app.action('save'))
    //);

    //$app.ifThisThenThat((app, context) =>
    //    app.if(context.page('BarcodeItems').list().barcode().field('barcode').row('barcode', context.barcode()))
    //        .then(() => app.row('barcode', context.barcode()))
    //);

    $app.ifThisThenThat((app, context) =>
        app.if(context.page('BarcodeItems').list().barcode().field('barcode'))
            .then(() => app.notify('Please select a product to assign a barcode.'))
    );

    //$app.ifThisThenThat(
    //    (app, context) =>
    //        app.if(context.page('BarcodeItems').editing().barcode().field('barcode'))
    //            .then(() => app.val('barcode', context.barcode()))
    //);

    //$app.ifThisThenThat(
    //    (app, context) =>
    //        app.if(context.page('BarcodeItems').reading().field('barcode').barcode())
    //            .then(() =>
    //                app.confirm('Assign the barcode ' + context.barcode() + ' to the product "' +
    //                    context.val('product') + '"?'))
    //            .then(() =>
    //                app.action('edit'))
    //            .then(() =>
    //                app.val('barcode', context.barcode()))
    //            .then(() =>
    //                app.action('save'))
    //);




})();