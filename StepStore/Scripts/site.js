/* =============================================
   STEPSTORE - JavaScript Principal
   ============================================= */

$(document).ready(function () {

    // ---- Auto-dismiss alerts after 4 seconds ----
    setTimeout(function () {
        $('.alert').fadeOut('slow');
    }, 4000);

    // ---- Navbar: resaltar enlace activo en móvil ----
    var path = window.location.pathname.toLowerCase();
    $('.navbar-nav .nav-link').each(function () {
        var href = $(this).attr('href');
        if (href && path.indexOf(href.toLowerCase()) !== -1 && href !== '/') {
            $(this).addClass('active');
        }
    });

    // ---- Confirmar eliminación con clase ss-confirm ----
    $(document).on('click', '.ss-confirm', function (e) {
        var msg = $(this).data('confirm') || '¿Estás seguro?';
        if (!confirm(msg)) e.preventDefault();
    });

    // ---- Actualizar badge del carrito en tiempo real ----
    actualizarBadgeCarrito();

    // ---- Quantity input: no permitir valores fuera de rango ----
    $(document).on('change', 'input[type="number"][name="cantidad"]', function () {
        var val = parseInt($(this).val());
        var min = parseInt($(this).attr('min')) || 1;
        var max = parseInt($(this).attr('max')) || 999;
        if (isNaN(val) || val < min) $(this).val(min);
        if (val > max) $(this).val(max);
    });

    // ---- Formatear precio en inputs del admin ----
    $(document).on('blur', 'input[name="Precio"]', function () {
        var val = parseFloat($(this).val());
        if (!isNaN(val) && val > 0) {
            // Mostrar en formato colombiano en un tooltip
            $(this).attr('title', '$' + val.toLocaleString('es-CO'));
        }
    });

    // ---- Tallas / Colores: activar label al click ----
    $(document).on('click', '.ss-size-tag, .ss-color-tag', function () {
        var container = $(this).closest('div');
        var cls = $(this).hasClass('ss-size-tag') ? '.ss-size-tag' : '.ss-color-tag';
        container.find(cls).removeClass('selected');
        $(this).addClass('selected');
    });

    // ---- Tabla admin: resaltar fila al pasar mouse ----
    $('.ss-table tbody tr').hover(
        function () { $(this).css('cursor', 'default'); }
    );

    // ---- Toast de confirmación al agregar al carrito ----
    var success = getUrlParam('added');
    if (success) {
        mostrarToast('✓ Producto agregado al carrito', 'success');
    }

});

// ---- Actualizar badge del carrito ----
function actualizarBadgeCarrito() {
    $.ajax({
        url: '/Cart/Cantidad',
        type: 'GET',
        success: function (data) {
            var badge = $('#cart-badge');
            if (data && data.cantidad !== undefined) {
                badge.text(data.cantidad);
                if (data.cantidad > 0) {
                    badge.show();
                } else {
                    badge.hide();
                }
            }
        },
        error: function () {
            // Silenciar errores de badge
        }
    });
}

// ---- Cambiar cantidad en detalle de producto ----
function cambiarCantidad(delta) {
    var input = document.getElementById('cantidad');
    if (!input) return;
    var val = parseInt(input.value) + delta;
    var max = parseInt(input.getAttribute('max')) || 99;
    if (val >= 1 && val <= max) {
        input.value = val;
    }
}

// ---- Mostrar toast personalizado ----
function mostrarToast(mensaje, tipo) {
    var color = tipo === 'success' ? '#e8c547' : '#ef4444';
    var toast = $('<div>')
        .text(mensaje)
        .css({
            position: 'fixed',
            bottom: '24px',
            right: '24px',
            background: color,
            color: tipo === 'success' ? '#000' : '#fff',
            padding: '12px 20px',
            borderRadius: '10px',
            fontWeight: '700',
            fontSize: '14px',
            zIndex: 9999,
            boxShadow: '0 4px 20px rgba(0,0,0,.4)',
            opacity: 0
        });

    $('body').append(toast);
    toast.animate({ opacity: 1, bottom: '32px' }, 300);

    setTimeout(function () {
        toast.animate({ opacity: 0, bottom: '16px' }, 300, function () {
            toast.remove();
        });
    }, 2500);
}

// ---- Obtener parámetro de URL ----
function getUrlParam(name) {
    var url = window.location.href;
    name = name.replace(/[\[\]]/g, '\\$&');
    var regex = new RegExp('[?&]' + name + '(=([^&#]*)|&|#|$)');
    var results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, ' '));
}
