// Catalogue search and cart interactions (US-002, US-004).
(function ($) {
    'use strict';

    function renderProducts(result) {
        var $list = $('[data-product-list]').empty();

        if (!result.items.length) {
            $list.append($('<p class="text-muted">').text('No products found.'));
        }

        $.each(result.items, function (_, product) {
            var $title = $('<h5 class="card-title">').text(product.name);
            var $price = $('<p class="card-text">').text(product.price.toFixed(2));
            var $button = $('<button class="btn btn-sm btn-outline-primary">')
                .attr('data-cart-add', product.id)
                .prop('disabled', !product.isInStock)
                .text(product.isInStock ? 'Add to cart' : 'Out of stock');

            $list.append(
                $('<div class="col">').append(
                    $('<div class="card h-100">').append(
                        $('<div class="card-body">').append($title, $price, $button))));
        });

        $('[data-product-count]').text(result.totalCount + ' product(s) found.');
    }

    $(document).on('submit', '[data-product-search]', function (event) {
        event.preventDefault();
        var $form = $(this);
        var $submit = $form.find('button[type="submit"]').prop('disabled', true);

        $.getJSON('/Products/Search', { keyword: $form.find('#keyword').val() })
            .done(renderProducts)
            .always(function () { $submit.prop('disabled', false); });
    });

    $(document).on('click', '[data-cart-add]', function () {
        var $button = $(this).prop('disabled', true);
        // TODO US-004: POST to /Cart/Add with the antiforgery token, then update the cart badge.
        $button.prop('disabled', false);
    });
})(jQuery);
