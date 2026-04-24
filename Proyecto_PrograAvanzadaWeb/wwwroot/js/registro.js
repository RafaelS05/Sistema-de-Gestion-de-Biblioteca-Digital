$(function () {

    $("#formRegistro").validate({
        rules: {
            CorreoElectronico: {
                required: true,
                email: true
            },
            Nombre: {
                required: true
            },
            Apellidos: {
                required: true
            },
            Contrasenna: {
                required: true,
                minlength: 6
            }
        },
        messages: {
            CorreoElectronico: {
                required: "Campo obligatorio",
                email: "Formato incorrecto"
            },
            Nombre: {
                required: "Campo obligatorio"
            },
            Apellidos: {
                required: "Campo obligatorio"
            },
            Contrasenna: {
                required: "Campo obligatorio",
                minlength: "Debe tener al menos 6 caracteres"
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