/**
 * ExcelImportExport — reusable component
 *
 * Usage:
 *   ExcelImportExport.init({
 *     exportBtnId:    'exportExcelBtn',
 *     importBtnId:    'importExcelBtn',
 *     modalId:        'importExcelModal',
 *     fileInputId:    'excelFileInput',
 *     getTableData:   () => [...],          // fn returning array of row objects
 *     getColumns:     () => ['Col1','Col2'],// fn returning header names in order
 *     fileName:       'SubMenuList',        // export filename (no extension)
 *     uniqueKey:      'subMenuCode',        // field used for duplicate detection
 *     onImport:       async (newRows) => {} // fn called with deduplicated rows
 *   });
 */
const ExcelImportExport = (() => {

    function init(opts) {
        _bindExport(opts);
        _bindImport(opts);
    }

    // ── EXPORT ────────────────────────────────────────────────────────────────

    function _bindExport({ exportBtnId, getTableData, getColumns, fileName }) {
        document.getElementById(exportBtnId)?.addEventListener('click', () => {
            const rows = getTableData();
            const cols = getColumns();
            const headers = [cols];

            const data = rows.map(row =>
                cols.map(col => row[col] ?? '')
            );

            const ws = XLSX.utils.aoa_to_sheet([...headers, ...data]);

            // Auto column widths
            ws['!cols'] = cols.map(col => ({
                wch: Math.max(col.length, 18)
            }));

            const wb = XLSX.utils.book_new();
            XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');
            XLSX.writeFile(wb, `${fileName}_${_today()}.xlsx`);
        });
    }

    // ── IMPORT ────────────────────────────────────────────────────────────────

    function _bindImport({ modalId, fileInputId, getTableData, uniqueKey, onImport, getColumns }) {
        const confirmBtn = document.getElementById(`${modalId}_confirmBtn`);
        const previewDiv = document.getElementById(`${modalId}_preview`);
        const fileInput = document.getElementById(fileInputId);
        let _parsed = [];

        fileInput?.addEventListener('change', function () {
            const file = this.files[0];
            if (!file) return;

            const reader = new FileReader();
            reader.onload = (e) => {
                const wb = XLSX.read(e.target.result, { type: 'array' });
                const ws = wb.Sheets[wb.SheetNames[0]];
                const rows = XLSX.utils.sheet_to_json(ws, { defval: '' });

                if (!rows.length) {
                    previewDiv.innerHTML = '<p class="text-danger">No data found in file.</p>';
                    _parsed = [];
                    return;
                }

                // Deduplicate against existing table data
                const existingKeys = new Set(
                    getTableData().map(r => String(r[uniqueKey] ?? '').toLowerCase())
                );

                const cols = getColumns();
                _parsed = rows.filter(row => {
                    const key = String(row[cols[0]] ?? '').toLowerCase(); // first col = unique key
                    return key && !existingKeys.has(key);
                });

                const skipped = rows.length - _parsed.length;

                previewDiv.innerHTML = `
                    <div class="alert alert-info mb-0">
                        <strong>${rows.length}</strong> row(s) read from file.<br>
                        <strong>${_parsed.length}</strong> new row(s) will be imported.<br>
                        ${skipped ? `<strong>${skipped}</strong> duplicate(s) skipped.` : ''}
                    </div>
                `;
            };
            reader.readAsArrayBuffer(file);
        });

        confirmBtn?.addEventListener('click', async () => {
            if (!_parsed.length) {
                Swal.fire({ icon: 'info', title: 'Nothing to Import', text: 'No new rows to add.' });
                return;
            }
            bootstrap.Modal.getInstance(document.getElementById(modalId))?.hide();
            await onImport(_parsed);
            fileInput.value = '';
            previewDiv.innerHTML = '';
            _parsed = [];
        });
    }

    function _today() {
        return new Date().toISOString().slice(0, 10);
    }

    return { init };
})();