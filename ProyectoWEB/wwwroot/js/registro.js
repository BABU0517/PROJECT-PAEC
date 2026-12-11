// Formulario de registro de agua: guarda en la BD (vía MVC -> API) y filtra el historial.
document.addEventListener("DOMContentLoaded", function () {
    const formulario = document.getElementById("formularioRegistro");
    if (!formulario) return;

    const campos = {
        movimiento: document.getElementById("tipoMovimiento"),
        litros: document.getElementById("cantidad"),
        edificio: document.getElementById("edificio"),
        persona: document.getElementById("persona"),
        fecha: document.getElementById("fecha")
    };
    const filtros = {
        fecha: document.getElementById("filtroFecha"),
        tipo: document.getElementById("filtroMovimiento"),
        edificio: document.getElementById("filtroEdificio"),
        persona: document.getElementById("filtroPersona")
    };
    const mensaje = document.getElementById("mensajeValidacion");
    const boton = document.getElementById("btnGuardar");
    const cuerpo = document.getElementById("cuerpoHistorial");
    const sinRegistros = document.getElementById("sinRegistros");

    function mostrar(texto, esError) {
        mensaje.style.color = esError ? "#b91c1c" : "#166534";
        mensaje.textContent = texto;
    }

    function textoOpcion(select) {
        return select.options[select.selectedIndex].text;
    }

    function formatearFecha(iso) { // yyyy-MM-dd -> dd/MM/yyyy
        const [a, m, d] = iso.split("-");
        return d + "/" + m + "/" + a;
    }

    function agregarOpcionSiFalta(select, valor, texto) {
        const existe = Array.from(select.options).some(function (o) { return o.value === valor; });
        if (!existe) select.add(new Option(texto, valor));
    }

    function aplicarFiltros() {
        let visibles = 0;
        cuerpo.querySelectorAll("tr.filaRegistro").forEach(function (fila) {
            const coincide =
                (!filtros.fecha.value || fila.dataset.fecha === filtros.fecha.value) &&
                (!filtros.tipo.value || fila.dataset.tipo === filtros.tipo.value) &&
                (!filtros.edificio.value || fila.dataset.edificio === filtros.edificio.value) &&
                (!filtros.persona.value || fila.dataset.registrado === filtros.persona.value);
            fila.hidden = !coincide;
            if (coincide) visibles++;
        });
        sinRegistros.hidden = visibles > 0;
        sinRegistros.textContent = cuerpo.children.length === 0
            ? "No hay registros todavía."
            : "Ningún registro coincide con los filtros.";
    }

    Object.values(filtros).forEach(function (f) { f.addEventListener("change", aplicarFiltros); });
    aplicarFiltros();

    function agregarFila(datos) {
        const fila = document.createElement("tr");
        fila.className = "filaRegistro";
        fila.dataset.edificio = datos.edificioId;
        fila.dataset.tipo = datos.movimientoId;
        fila.dataset.fecha = datos.fecha;
        fila.dataset.registrado = datos.persona;

        [formatearFecha(datos.fecha), datos.movimiento,
         datos.litros.toLocaleString("es-MX") + " L", datos.edificio, datos.persona]
            .forEach(function (texto) {
                const td = document.createElement("td");
                td.textContent = texto;
                fila.appendChild(td);
            });

        cuerpo.prepend(fila);
        agregarOpcionSiFalta(filtros.fecha, datos.fecha, formatearFecha(datos.fecha));
        agregarOpcionSiFalta(filtros.persona, datos.persona, datos.persona);
        aplicarFiltros();
    }

    formulario.addEventListener("submit", async function (evento) {
        evento.preventDefault();
        mostrar("", true);

        if (!formulario.checkValidity()) {
            formulario.reportValidity();
            return;
        }

        const litros = Number(campos.litros.value);
        if (!Number.isInteger(litros) || litros <= 0) {
            mostrar("Escribe una cantidad de litros entera y mayor que cero.", true);
            return;
        }
        const persona = campos.persona.value.trim();
        if (!persona) {
            mostrar("Escribe el nombre de quien registra.", true);
            return;
        }

        const datos = {
            claveMovimiento: Number(campos.movimiento.value),
            cantidadLitros: litros,
            claveEdificio: campos.edificio.value,
            nombreRegistrador: persona,
            fecha: campos.fecha.value
        };

        boton.disabled = true;
        boton.textContent = "Guardando...";
        try {
            const respuesta = await fetch("/RegistroDatos/Guardar", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(datos)
            });
            const cuerpoRespuesta = await respuesta.json().catch(function () { return {}; });

            if (!respuesta.ok) {
                mostrar(cuerpoRespuesta.mensaje || "No se pudo guardar el registro.", true);
                return;
            }

            agregarFila({
                fecha: datos.fecha,
                movimientoId: String(datos.claveMovimiento),
                movimiento: textoOpcion(campos.movimiento),
                litros: litros,
                edificioId: datos.claveEdificio,
                edificio: textoOpcion(campos.edificio),
                persona: persona
            });

            const fechaConservada = campos.fecha.value;
            formulario.reset();
            campos.fecha.value = fechaConservada;
            mostrar("Registro guardado correctamente (folio " + cuerpoRespuesta.clave + ").", false);
        } catch (error) {
            mostrar("No se pudo conectar con el servidor. Intenta de nuevo.", true);
        } finally {
            boton.disabled = false;
            boton.textContent = "Guardar Registro";
        }
    });
});
