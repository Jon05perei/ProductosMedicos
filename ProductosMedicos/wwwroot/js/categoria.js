(() => {
    const Categoria = {
        tabla: null,

        init() {
            this.inicializarTabla();
            this.registrarEventos();
        },

        inicializarTabla() {
            this.tabla = $('#tblCategoria').DataTable({
                ajax: {
                    url: 'Categoria/GetCategorias',
                    type: 'GET',
                    dataSrc: 'dato'
                },
                columns: [
                    { data: 'id' },
                    { data: 'nombre' },
                    { data: 'descripcion' },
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

        registrarEventos() {
            $('#tblCategoria').on('click', '.btn-editar', function () {
                Categoria.cargarCategoria($(this).data('id'));
            });

            $('#tblCategoria').on('click', '.btn-eliminar', function () {
                Categoria.eliminarCategoria($(this).data('id'));
            });

            $('#btnGuardarCategoria').on('click', () => Categoria.guardarCategoria());
            $('#btnEditarCategoria').on('click', () => Categoria.editarCategoria());

            $('#modalCrearCategoria').on('hidden.bs.modal', function () {
                $('#formCrearCategoria')[0].reset();
            });
        },

        guardarCategoria() {
            const form = $('#formCrearCategoria');
            if (!form.valid()) return;
            $.ajax({
                url: form.attr('action'),
                type: 'POST',
                data: form.serialize(),
                success(respuesta) {
                    if (respuesta.esCorrecto) {
                        $('#modalCrearCategoria').modal('hide');
                        form[0].reset();
                        Categoria.tabla.ajax.reload();
                        Swal.fire('Correcto', respuesta.mensaje, 'success');
                    } else {
                        Swal.fire('Error', respuesta.mensaje, 'error');
                    }
                }
            });
        },

        editarCategoria() {
            const form = $('#formEditarCategoria');
            if (!form.valid()) return;
            $.ajax({
                url: form.attr('action'),
                type: 'POST',
                data: form.serialize(),
                success(respuesta) {
                    if (respuesta.esCorrecto) {
                        $('#modalEditarCategoria').modal('hide');
                        Categoria.tabla.ajax.reload();
                        Swal.fire('Correcto', respuesta.mensaje, 'success');
                    } else {
                        Swal.fire('Error', respuesta.mensaje, 'error');
                    }
                }
            });
        },

        eliminarCategoria(id) {
            Swal.fire({
                title: '¿Estás seguro?',
                text: 'Esta acción eliminará la categoría permanentemente.',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonText: 'Sí, eliminar',
                cancelButtonText: 'Cancelar'
            }).then(result => {
                if (result.isConfirmed) {
                    $.ajax({
                        url: `/Categoria/DeleteCategoria?id=${id}`,
                        type: 'DELETE',
                        success(respuesta) {
                            if (respuesta.esCorrecto) {
                                Categoria.tabla.ajax.reload();
                                Swal.fire('Eliminado', 'Categoría eliminada correctamente', 'success');
                            } else {
                                Swal.fire('Error', respuesta.mensaje, 'error');
                            }
                        }
                    });
                }
            });
        },

        cargarCategoria(id) {
            $.get(`/Categoria/GetCategoriaById?id=${id}`, function (resultado) {
                if (resultado.esCorrecto) {
                    const d = resultado.dato;
                    $('#formEditarCategoria input[name="Id"]').val(d.id);
                    $('#formEditarCategoria input[name="Nombre"]').val(d.nombre);
                    $('#formEditarCategoria textarea[name="Descripcion"]').val(d.descripcion);
                    $('#modalEditarCategoria').modal('show');
                }
            });
        }
    };

    $(document).ready(() => Categoria.init());
})();