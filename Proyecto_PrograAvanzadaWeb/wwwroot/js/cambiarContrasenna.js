$(function () {
    $("#formCambiarContrasenna").validate({
        rules: {
            ContrasennaActual: {
                required: true
            },
            NuevaContrasenna: {
                required: true,
                minlength: 8
            },
            ConfirmarContrasenna: {
                required: true,
                equalTo: "#NuevaContrasenna"
            }
        },
        messages: {
            ContrasennaActual: {
                required: "Campo obligatorio"
            },
            NuevaContrasenna: {
                required: "Campo obligatorio",
                minlength: "Debe tener al menos 8 caracteres"
            },
            ConfirmarContrasenna: {
                required: "Campo obligatorio",
                equalTo: "Las contraseñas no coinciden"
            }
        },
        errorClass: "text-danger",
        errorElement: "span",
        highlight: function (element) {
            $(element).addClass("is-invalid");
        },
        unhighlight: function (element) {
            $(element).removeClass("is-invalid");
        }
    });
});