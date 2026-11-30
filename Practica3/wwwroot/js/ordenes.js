$(document).ready(function () {

    const api = "/api/ordenes";

    let ordenes = [];

    const estados = {
        Pendiente: {
            texto: "Pendiente",
            clase: "bg-warning text-dark",
            siguiente: "EnReparacion",
            accion: "Iniciar reparacion"
        },
        EnReparacion: {
            texto: "En reparacion",
            clase: "bg-primary",
            siguiente: "Reparado",
            accion: "Marcar reparado"
        },
        Reparado: {
            texto: "Reparado",
            clase: "bg-success",
            siguiente: "Entregado",
            accion: "Entregar"
        },
        Entregado: {
            texto: "Entregado",
            clase: "bg-secondary",
            siguiente: null,
            accion: null
        }
    };

    function formatoCosto(valor) {
        return new Intl.NumberFormat("es-CR", {
            style: "currency",
            currency: "CRC"
        }).format(valor);
    }

    function mostrarMensaje(texto, tipo) {

        $("#mensaje")
            .removeClass("d-none alert-success alert-danger alert-warning")
            .addClass("alert-" + tipo)
            .text(texto);

    }

    function manejarError(xhr) {

        if (xhr.status === 401) {
            mostrarMensaje(
                "Su sesion ha expirado. Inicie sesion nuevamente.",
                "warning"
            );
            return;
        }

        if (xhr.status === 403) {
            mostrarMensaje(
                "No tiene permisos para realizar esta accion.",
                "danger"
            );
            return;
        }

        const respuesta = xhr.responseJSON;

        const mensaje =
            respuesta?.detail ||
            respuesta?.title ||
            "Ocurrio un error al procesar la solicitud.";

        mostrarMensaje(mensaje, "danger");

    }

    function actualizarContadores() {

        $("#totalOrdenes").text(ordenes.length);

        $("#totalPendientes").text(
            ordenes.filter(o => o.estado === "Pendiente").length
        );

        $("#totalReparacion").text(
            ordenes.filter(o => o.estado === "EnReparacion").length
        );

        $("#totalReparadas").text(
            ordenes.filter(o => o.estado === "Reparado").length
        );

        $("#totalEntregadas").text(
            ordenes.filter(o => o.estado === "Entregado").length
        );

    }

    function renderizarTabla() {

        const filtro = $("#filtroEstado").val();

        const filtradas = filtro
            ? ordenes.filter(o => o.estado === filtro)
            : ordenes;

        const tabla = $("#tablaOrdenes");

        tabla.empty();

        if (filtradas.length === 0) {

            tabla.append(
                $("<tr>").append(
                    $("<td>")
                        .attr("colspan", 6)
                        .addClass("text-center text-muted py-4")
                        .text("No hay ordenes para mostrar.")
                )
            );

            return;
        }

        filtradas.forEach(function (orden) {

            const estado = estados[orden.estado];

            const fila = $("<tr>");

            fila.append($("<td>").text(orden.id));
            fila.append($("<td>").text(orden.cliente));
            fila.append($("<td>").text(orden.equipo));
            fila.append($("<td>").text(formatoCosto(orden.costoEstimado)));

            const etiqueta = $("<span>")
                .addClass("badge " + (estado?.clase || "bg-secondary"))
                .text(estado?.texto || orden.estado);

            fila.append($("<td>").append(etiqueta));

            const acciones = $("<td>");

            const botonDetalle = $("<button>")
                .addClass("btn btn-sm btn-outline-primary me-1 mb-1")
                .text("Ver")
                .on("click", function () {
                    consultarDetalle(orden.id);
                });

            acciones.append(botonDetalle);

            if (estado?.siguiente) {

                const botonEstado = $("<button>")
                    .addClass("btn btn-sm btn-success me-1 mb-1")
                    .text(estado.accion)
                    .on("click", function () {
                        actualizarEstado(
                            orden.id,
                            estado.siguiente,
                            $(this)
                        );
                    });

                acciones.append(botonEstado);
            }

            if (orden.estado === "Pendiente") {

                const botonEliminar = $("<button>")
                    .addClass("btn btn-sm btn-outline-danger mb-1")
                    .text("Eliminar")
                    .on("click", function () {
                        eliminarOrden(orden.id, $(this));
                    });

                acciones.append(botonEliminar);
            }

            fila.append(acciones);

            tabla.append(fila);

        });

    }

    function cargarOrdenes() {

        $.ajax({
            url: api,
            type: "GET",
            dataType: "json",

            success: function (data) {

                ordenes = data;

                actualizarContadores();
                renderizarTabla();

            },

            error: function (xhr) {

                manejarError(xhr);

                ordenes = [];

                actualizarContadores();

                $("#tablaOrdenes").empty().append(
                    $("<tr>").append(
                        $("<td>")
                            .attr("colspan", 6)
                            .addClass("text-center text-danger")
                            .text("No se pudieron cargar las ordenes.")
                    )
                );

            }
        });

    }

    function consultarDetalle(id) {

        $.ajax({

            url: api + "/" + id,
            type: "GET",

            success: function (orden) {

                $("#detalleCliente").text(orden.cliente);
                $("#detalleEquipo").text(orden.equipo);
                $("#detalleDescripcion").text(orden.descripcion);
                $("#detalleServicio").text(orden.tipoServicio);
                $("#detalleCosto").text(formatoCosto(orden.costoEstimado));

                $("#detalleEstado").text(
                    estados[orden.estado]?.texto || orden.estado
                );

                $("#detalleFecha").text(
                    new Date(orden.fechaIngreso).toLocaleDateString("es-CR")
                );

                bootstrap.Modal.getOrCreateInstance(
                    document.getElementById("modalDetalle")
                ).show();

            },

            error: manejarError

        });

    }

    function actualizarEstado(id, nuevoEstado, boton) {

        if (!confirm(
            "Desea cambiar el estado a " +
            estados[nuevoEstado].texto + "?"
        )) {
            return;
        }

        boton.prop("disabled", true);

        $.ajax({

            url: api + "/" + id + "/estado",
            type: "PUT",
            contentType: "application/json",

            data: JSON.stringify({
                estado: nuevoEstado
            }),

            success: function () {

                mostrarMensaje(
                    "Estado actualizado correctamente.",
                    "success"
                );

                cargarOrdenes();

            },

            error: manejarError,

            complete: function () {
                boton.prop("disabled", false);
            }

        });

    }

    function eliminarOrden(id, boton) {

        if (!confirm("Desea eliminar esta orden pendiente?")) {
            return;
        }

        boton.prop("disabled", true);

        $.ajax({

            url: api + "/" + id,
            type: "DELETE",

            success: function () {

                mostrarMensaje(
                    "Orden eliminada correctamente.",
                    "success"
                );

                cargarOrdenes();

            },

            error: manejarError,

            complete: function () {
                boton.prop("disabled", false);
            }

        });

    }

    $("#filtroEstado").on("change", function () {
        renderizarTabla();
    });

    $("#btnActualizar").on("click", function () {
        cargarOrdenes();
    });

    cargarOrdenes();

});
