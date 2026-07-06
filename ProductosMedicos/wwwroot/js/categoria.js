// ESQUELETO (parte "CRUD Categorías").
// La estructura del módulo ya está lista; falta implementar cada método (ver TODO).
// Patrón del proyecto: DataTables para listar, modales Bootstrap para crear/editar,
// SweetAlert para mensajes y jQuery AJAX contra el controlador.
(() => {

    const Categoria = {
        tabla: null,
        init() {
            this.inicializarTabla();
            this.registrarEventos();
        },
        inicializarTabla() {
            // TODO: inicializar DataTable sobre #tblCategoria con ajax a 'Categoria/GetCategorias'
            //       (dataSrc: 'dato') y columnas: id, nombre, descripcion y acciones (editar/eliminar).
        },
        registrarEventos() {
            // TODO: registrar los eventos de los botones:
            //       - .btn-editar  -> cargarCategoria(id)
            //       - .btn-eliminar -> eliminarCategoria(id)
            //       - #btnGuardarCategoria -> guardarCategoria()
            //       - #btnEditarCategoria  -> editarCategoria()
        },
        guardarCategoria() {
            // TODO: validar #formCrearCategoria y enviarlo por AJAX (POST) a CreateCategoria;
            //       si respuesta.esCorrecto, cerrar modal, recargar tabla y mostrar SweetAlert de éxito.
        },
        editarCategoria() {
            // TODO: validar #formEditarCategoria y enviarlo por AJAX (POST) a UpdateCategoria.
        },
        eliminarCategoria(id) {
            // TODO: confirmar con SweetAlert y, si se confirma, llamar por AJAX (DELETE)
            //       a /Categoria/DeleteCategoria?id=... y recargar la tabla.
        },
        cargarCategoria(id) {
            // TODO: obtener la categoría por id (/Categoria/GetCategoriaById?id=...),
            //       pintar los datos en el formulario de edición y mostrar #modalEditarCategoria.
        }
    };

    $(document).ready(() => Categoria.init());

})();
