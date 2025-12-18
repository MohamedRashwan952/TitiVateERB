$(document).ready(function () {
    var table = $('#example').DataTable({
        dom: '<"row mb-3"<"col-md-3"l><"col-md-6 text-center"B><"col-md-3"f>>rtip',
        buttons: [
            {
                extend: 'collection',
                text: '<i class="fas fa-file-export me-1"></i> Export',
                className: 'btn btn-primary btn-lg mx-1',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        text: '<i class="fas fa-file-excel me-1"></i> Excel',
                        className: 'dropdown-item'
                    },
                    {
                        extend: 'csvHtml5',
                        text: '<i class="fas fa-file-csv me-1"></i> CSV',
                        className: 'dropdown-item'
                    },
                    {
                        extend: 'pdfHtml5',
                        text: '<i class="fas fa-file-pdf me-1"></i> PDF',
                        className: 'dropdown-item'
                    },
                    {
                        extend: 'print',
                        text: '<i class="fas fa-print me-1"></i> Print',
                        className: 'dropdown-item'
                    }
                ],
                collectionLayout: 'fixed two-column'
            },
            {
                text: '<i class="fas fa-eye-slash me-1"></i> Show/Hide Columns',
                className: 'btn btn-dark btn-lg mx-1',
                action: function () {
                    $('#columnModal').modal('show');
                }
            }
        ],
        responsive: true,
        scrollX: true,
        fixedHeader: false,
        lengthMenu: [[10, 20, 30, 50, 100, -1], [10, 20, 30, 50, 100, "All"]],
        language: {
            lengthMenu: "Show _MENU_ Rows",
            info: "Showing _START_ to _END_ of _TOTAL_ Rows",
            paginate: {
                next: "Next",
                previous: "Previous"
            }
        },
        initComplete: function () {
            var api = this.api();
            $('#columnList').empty();

            api.columns().every(function (index) {
                var column = this;
                var colTitle = $(column.header()).text().trim();
                var checked = column.visible() ? 'checked' : '';

                $('#columnList').append(
                    `<div class="form-check">
                        <input class="form-check-input column-toggle" type="checkbox" value="${index}" id="col${index}" ${checked}>
                        <label class="form-check-label" for="col${index}">${colTitle}</label>
                    </div>`
                );
            });

            $('#columnList').on('change', '.column-toggle', function () {
                var index = parseInt($(this).val());
                var column = api.column(index);
                column.visible(this.checked);
            });

            // إعادة ترتيب الأدوات
            var wrapper = $('#example').closest('.datatable-wrapper');
            wrapper.find('.dataTables_length').appendTo(wrapper.find('#table_length'));
            wrapper.find('.dataTables_filter').appendTo(wrapper.find('#table_filter'));
            wrapper.find('.dt-buttons').appendTo(wrapper.find('#table_buttons'));
        }
    });
});





//$(document).ready(function () {
//    var table = $('#example').DataTable({
//        dom: '<"row mb-3"<"col-md-3"l><"col-md-6 text-center"B><"col-md-3"f>>rtip',
//        buttons: [
//            {
//                extend: 'collection',
//                text: 'Export',
//                buttons: ['excelHtml5', 'csvHtml5', 'pdfHtml5', 'print'],
//                collectionLayout: 'fixed two-column'
//            },
//            {
//                text: 'Show/Hide Columns',
//                className: 'btn btn-outline-dark btn-sm',
//                action: function () {
//                    $('#columnModal').modal('show');
//                }
//            }
//        ],
//        responsive: true,
//        scrollX: true,
//        fixedHeader: false,
//        lengthMenu: [[10, 20, 30, 50, 100, -1], [10, 20, 30, 50, 100, "All"]],
//        language: {
//            lengthMenu: "Show _MENU_ Row",
//            info: "Show _START_ To _END_ From _TOTAL_ Row",
//            paginate: {
//                next: "Next",
//                previous: "Previous"
//            }
//            // 👇 لا نخفي `search` هنا، نخليه يظهر
//        },
//        initComplete: function () {
//            // توليد الأعمدة داخل المودال
//            var api = this.api();
//            $('#columnList').empty();

//            api.columns().every(function (index) {
//                var column = this;
//                var colTitle = $(column.header()).text().trim();
//                var checked = column.visible() ? 'checked' : '';

//                $('#columnList').append(
//                    `<div class="form-check">
//                        <input class="form-check-input column-toggle" type="checkbox" value="${index}" id="col${index}" ${checked}>
//                        <label class="form-check-label" for="col${index}">${colTitle}</label>
//                    </div>`
//                );
//            });

//            $('#columnList').on('change', '.column-toggle', function () {
//                var index = parseInt($(this).val());
//                var column = api.column(index);
//                column.visible(this.checked);
//            });

//            // نقل أدوات DataTable
//            var wrapper = $('#example').closest('.datatable-wrapper');
//            wrapper.find('.dataTables_length').appendTo(wrapper.find('#table_length'));
//            wrapper.find('.dataTables_filter').appendTo(wrapper.find('#table_filter'));
//            wrapper.find('.dt-buttons').appendTo(wrapper.find('#table_buttons'));
//        }
//    });
//});
