document.addEventListener("DOMContentLoaded", function () {

    const buscador = document.getElementById("buscar");
    const formulario = document.getElementById("formRegistro");
    const cuerpoTabla = document.getElementById("filas");
    const mensajeSinResultados =
        document.getElementById("sinResultados");
    const mensaje = document.getElementById("mensaje");

    // Buscar registros en la tabla.
    buscador.addEventListener("input", function () {

        const texto = buscador.value
            .trim()
            .toLocaleLowerCase("es");

        let visibles = 0;

        cuerpoTabla.querySelectorAll("tr").forEach(function (fila) {

            const contenido = fila.textContent
                .toLocaleLowerCase("es");

            const coincide = contenido.includes(texto);

            fila.hidden = !coincide;

            if (coincide) {
                visibles++;
            }
        });

        mensajeSinResultados.hidden = visibles > 0;
    });

    // Validar el formulario y agregar un registro.
    formulario.addEventListener("submit", function (evento) {

        evento.preventDefault();

        if (!formulario.checkValidity()) {
            formulario.reportValidity();
            return;
        }

        const fecha =
            document.getElementById("fecha").value;

        const edificio =
            document.getElementById("edificio").value;

        const movimiento =
            document.getElementById("movimiento").value;

        const litros =
            Number(document.getElementById("litros").value);

        // Validar que los litros sean un número entero positivo.
        if (!Number.isInteger(litros) || litros <= 0) {
            mensaje.textContent =
                "Escribe una cantidad de litros mayor que cero.";
            return;
        }

        // Crear una nueva fila.
        const fila = document.createElement("tr");

        const datos = [
            fecha,
            edificio,
            movimiento,
            String(litros)
        ];

        datos.forEach(function (dato) {

            const celda = document.createElement("td");

            celda.textContent = dato;

            fila.appendChild(celda);
        });

        // Agregar el registro al inicio de la tabla.
        cuerpoTabla.prepend(fila);

        // Limpiar el formulario.
        formulario.reset();

        mensaje.textContent =
            "Registro agregado correctamente.";

        // Actualizar la búsqueda.
        buscador.dispatchEvent(new Event("input"));
    });

});