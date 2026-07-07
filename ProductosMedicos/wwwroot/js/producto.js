(() => {
    const Producto = {
        tabla: null,

        init() {
            this.inicializarTabla();
            this.cargarCombosCategoria();
            this.registrarEventos();
        },

        inicializarTabla() {
            this.tabla = $('#tblProducto').DataTable({
                ajax: {
                    url: 'Producto/GetProductos',
                    type: 'GET',
                    dataSrc: 'dato'
                },
                columns: [
                    { data: 'id' },
                    { data: 'nombre' },
                    {
                        data: 'precio',
                        render: (data) => `₡${Number(data).toLocaleString('es-CR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`
                    },
                    { data: 'nombreCategoria' },
                    {
                        data: null,
                        orderable: false,
                        render: (data, type, row) => `
                            <button class="btn btn-sm btn-primary btn-editar" data-id="${row.id}">Editar</button>
                            <button class="btn btn-sm btn-danger btn-eliminar" data-id="${row.id}">Eliminar</button>
                        `
                    }
                ],
                language: {
                    url: 'https://cdn.datatables.net/plug-ins/1.13.6/i18n/es-ES.json'
                }
            });
        },

        cargarCombosCategoria() {
            $.get('/Producto/GetCategoriasParaCombo', function(resultado) {
                if (resultado.esCorrecto && resultado.dato) {
                    const opciones = resultado.dato
                        .map(c => `<option value="${c.id}">${c.nombre}</option>`)
                        .join('');
                    // Se conserva la primera opción "-- Seleccione --" y se añaden las categorías.
                    $('#cmbCategoriaCrear').append(opciones);
                    $('#cmbCategoriaEditar').append(opciones);
                }
            });
        },

        registrarEventos() {
            $('#tblProducto').on('click', '.btn-editar', function() {
                Producto.cargarProducto($(this).data('id'));
            });

            $('#tblProducto').on('click', '.btn-eliminar', function() {
                Producto.eliminarProducto($(this).data('id'));
            });

            $('#btnGuardarProducto').on('click', () => Producto.guardarProducto());
            $('#btnEditarProducto').on('click', () => Producto.editarProducto());

            $('#modalCrearProducto').on('hidden.bs.modal', function() {
                $('#formCrearProducto')[0].reset();
            });
        },

        guardarProducto() {
            const form = $('#formCrearProducto');
            if (!form.valid()) return;
            $.ajax({
                url: form.attr('action'),
                type: 'POST',
                data: form.serialize(),
                success(respuesta) {
                    if (respuesta.esCorrecto) {
                        $('#modalCrearProducto').modal('hide');
                        form[0].reset();
                        Producto.tabla.ajax.reload();
                        Swal.fire('Correcto', respuesta.mensaje, 'success');
                    } else {
                        Swal.fire('Error', respuesta.mensaje, 'error');
                    }
                }
            });
        },

        editarProducto() {
            const form = $('#formEditarProducto');
            if (!form.valid()) return;
            $.ajax({
                url: form.attr('action'),
                type: 'POST',
                data: form.serialize(),
                success(respuesta) {
                    if (respuesta.esCorrecto) {
                        $('#modalEditarProducto').modal('hide');
                        Producto.tabla.ajax.reload();
                        Swal.fire('Correcto', respuesta.mensaje, 'success');
                    } else {
                        Swal.fire('Error', respuesta.mensaje, 'error');
                    }
                }
            });
        },

        eliminarProducto(id) {
            Swal.fire({
                title: '¿Estás seguro?',
                text: 'Esta acción eliminará el producto permanentemente.',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonText: 'Sí, eliminar',
                cancelButtonText: 'Cancelar'
            }).then(result => {
                if (result.isConfirmed) {
                    $.ajax({
                        url: `/Producto/DeleteProducto?id=${id}`,
                        type: 'DELETE',
                        success(respuesta) {
                            if (respuesta.esCorrecto) {
                                Producto.tabla.ajax.reload();
                                Swal.fire('Eliminado', 'Producto eliminado correctamente', 'success');
                            } else {
                                Swal.fire('Error', respuesta.mensaje, 'error');
                            }
                        }
                    });
                }
            });
        },

        cargarProducto(id) {
            $.get(`/Producto/GetProductoById?id=${id}`, function(resultado) {
                if (resultado.esCorrecto) {
                    const d = resultado.dato;
                    $('#formEditarProducto input[name="Id"]').val(d.id);
                    $('#formEditarProducto input[name="Nombre"]').val(d.nombre);
                    $('#formEditarProducto input[name="Precio"]').val(d.precio);
                    $('#formEditarProducto select[name="Fkcategoria"]').val(d.fkcategoria);
                    $('#modalEditarProducto').modal('show');
                }
            });
        }
    };

    $(document).ready(() => Producto.init());
})();