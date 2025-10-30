
        document.addEventListener('DOMContentLoaded', function () {
            // Initialize all tables with pagination
            initTables();

            // Initialize date pickers
            initDatePickers();

            // Set up event listeners
            setupEventListeners();
        });

        // Global variables to track pagination state per table
        const tableStates = new Map();

        function initTables() {
            const tables = document.querySelectorAll('.paginated-table');

            tables.forEach(table => {
                // Get rows per page from class name (applypaginationX)
                const rowsPerPage = parseInt(table.className.match(/applypagination(\d+)/)[1]) || 10;

                // Store initial state for this table
                const tableId = table.closest('.table-container').id || `table-${Math.random().toString(36).substr(2, 9)}`;
                table.closest('.table-container').id = tableId;

                tableStates.set(tableId, {
                    currentPage: 1,
                    rowsPerPage: rowsPerPage,
                    filteredData: getAllTableRows(table),
                    searchTerm: '',
                    fromDate: null,
                    toDate: null
                });

                // Initialize pagination
                updatePagination(table);
                renderTablePage(table);
            });
        }

        function initDatePickers() {
            document.querySelectorAll('.from-date').forEach(input => {
                flatpickr(input, {
                    dateFormat: "d/m/Y",
                    onChange: function (selectedDates, dateStr, instance) {
                        const tableContainer = input.closest('.table-container');
                        const tableId = tableContainer.id;
                        const tableState = tableStates.get(tableId);

                        tableState.fromDate = selectedDates[0] || null;
                        tableState.currentPage = 1;

                        filterTableData(tableContainer);
                        updatePagination(tableContainer.querySelector('table'));
                        renderTablePage(tableContainer.querySelector('table'));
                    }
                });
            });

            document.querySelectorAll('.to-date').forEach(input => {
                flatpickr(input, {
                    dateFormat: "d/m/Y",
                    onChange: function (selectedDates, dateStr, instance) {
                        const tableContainer = input.closest('.table-container');
                        const tableId = tableContainer.id;
                        const tableState = tableStates.get(tableId);

                        tableState.toDate = selectedDates[0] || null;
                        tableState.currentPage = 1;

                        filterTableData(tableContainer);
                        updatePagination(tableContainer.querySelector('table'));
                        renderTablePage(tableContainer.querySelector('table'));
                    }
                });
            });
        }

        function setupEventListeners() {
            // Search input
            document.querySelectorAll('.table-search').forEach(input => {
                input.addEventListener('input', function () {
                    const tableContainer = this.closest('.table-container');
                    const tableId = tableContainer.id;
                    const tableState = tableStates.get(tableId);

                    tableState.searchTerm = this.value.toLowerCase();
                    tableState.currentPage = 1;

                    filterTableData(tableContainer);
                    updatePagination(tableContainer.querySelector('table'));
                    renderTablePage(tableContainer.querySelector('table'));
                });
            });

            // Refresh buttons
            document.querySelectorAll('.refresh-table').forEach(button => {
                button.addEventListener('click', function () {
                    const icon = this.querySelector('.refresh-icon');
                    icon.classList.add('spin');

                    const tableContainer = this.closest('.table-container');
                    const tableId = tableContainer.id;
                    const tableState = tableStates.get(tableId);

                    // Reset filters
                    tableState.searchTerm = '';
                    tableState.fromDate = null;
                    tableState.toDate = null;
                    tableState.currentPage = 1;

                    // Clear inputs
                    tableContainer.querySelector('.table-search').value = '';
                    tableContainer.querySelector('.from-date').value = '';
                    tableContainer.querySelector('.to-date').value = '';

                    // Reset flatpickr instances
                    const fromDatePicker = tableContainer.querySelector('.from-date')._flatpickr;
                    const toDatePicker = tableContainer.querySelector('.to-date')._flatpickr;
                    if (fromDatePicker) fromDatePicker.clear();
                    if (toDatePicker) toDatePicker.clear();

                    // Reset data and re-render
                    tableState.filteredData = getAllTableRows(tableContainer.querySelector('table'));

                    setTimeout(() => {
                        filterTableData(tableContainer);
                        updatePagination(tableContainer.querySelector('table'));
                        renderTablePage(tableContainer.querySelector('table'));
                        icon.classList.remove('spin');
                    }, 300);
                });
            });

            // Export buttons
            document.querySelectorAll('.pdfdownload').forEach(button => {
                button.addEventListener('click', function () {
                    const tableContainer = this.closest('.table-container');
                    const reportTitle = getReportTitle(this);
                    exportPDF(tableContainer, reportTitle);
                });
            });

            document.querySelectorAll('.exceldownload').forEach(button => {
                button.addEventListener('click', function () {
                    const tableContainer = this.closest('.table-container');
                    const reportTitle = getReportTitle(this);
                    exportExcel(tableContainer, reportTitle);
                });
            });

            // View buttons (delegated)
            document.addEventListener('click', function (e) {
                if (e.target.classList.contains('view-button')) {
                    const rowId = e.target.dataset.id;
                    const row = e.target.closest('tr');
                    const rowData = {};

                    // Get all cells in the row except checkbox and view button
                    const headers = row.closest('table').querySelectorAll('th:not(.checkbox-col):not(.view-col)');
                    const cells = row.querySelectorAll('td:not(.checkbox-col):not(.view-col)');

                    headers.forEach((header, index) => {
                        if (index < cells.length) {
                            rowData[header.textContent.trim()] = cells[index].textContent.trim();
                        }
                    });

                    alert(`Viewing details for ID: ${rowId}\n${Object.entries(rowData).map(([key, value]) => `${key}: ${value}`).join('\n')}`);
                }
            });

            // Select all checkboxes
            document.addEventListener('change', function (e) {
                if (e.target.matches('input[type="checkbox"][id^="selectAll"]')) {
                    const tableContainer = e.target.closest('.table-container');
                    const table = tableContainer.querySelector('table');
                    const isChecked = e.target.checked;

                    table.querySelectorAll('.row-check').forEach(checkbox => {
                        checkbox.checked = isChecked;
                        const row = checkbox.closest('tr');
                        row.classList.toggle('selected', isChecked);
                    });
                }

                // Individual row checkboxes
                if (e.target.matches('.row-check')) {
                    const row = e.target.closest('tr');
                    row.classList.toggle('selected', e.target.checked);

                    // Update "select all" checkbox state
                    const tableContainer = e.target.closest('.table-container');
                    const table = tableContainer.querySelector('table');
                    const allCheckboxes = Array.from(table.querySelectorAll('.row-check'));
                    const selectAll = table.querySelector('input[type="checkbox"][id^="selectAll"]');

                    if (selectAll) {
                        selectAll.checked = allCheckboxes.every(cb => cb.checked);
                        selectAll.indeterminate = !selectAll.checked && allCheckboxes.some(cb => cb.checked);
                    }
                }
            });

            // Export dropdown toggle
            document.querySelectorAll('.export-button').forEach(button => {
                button.addEventListener('click', function () {
                    const dropdown = this.closest('.export-dropdown');
                    dropdown.classList.toggle('show');
                });
            });

            // Close dropdowns when clicking outside
            document.addEventListener('click', function (e) {
                if (!e.target.closest('.export-dropdown')) {
                    document.querySelectorAll('.export-dropdown').forEach(dropdown => {
                        dropdown.classList.remove('show');
                    });
                }
            });
        }

        function getAllTableRows(table) {
            const rows = Array.from(table.querySelectorAll('tbody tr'));
            return rows.map(row => {
                const rowData = {};
                const headers = table.querySelectorAll('th:not(.checkbox-col):not(.view-col)');
                const cells = row.querySelectorAll('td:not(.checkbox-col):not(.view-col)');

                headers.forEach((header, index) => {
                    if (index < cells.length) {
                        const headerText = header.textContent.trim();
                        const cellValue = cells[index].textContent.trim();

                        // Check if this is a date column
                        if (header.classList.contains('date-col-align')) {
                            // Parse date in DD/MM/YYYY format
                            const dateParts = cellValue.split('/');
                            if (dateParts.length === 3) {
                                rowData[headerText] = new Date(
                                    parseInt(dateParts[2]),
                                    parseInt(dateParts[1]) - 1,
                                    parseInt(dateParts[0])
                                );
                            } else {
                                rowData[headerText] = cellValue;
                            }
                        } else {
                            rowData[headerText] = cellValue;
                        }
                    }
                });

                // Add the DOM element reference
                rowData._element = row;

                return rowData;
            });
        }

        function filterTableData(tableContainer) {
            const tableId = tableContainer.id;
            const tableState = tableStates.get(tableId);
            const table = tableContainer.querySelector('table');
            const allRows = getAllTableRows(table);

            // Reset all rows to be considered for filtering
            tableState.filteredData = allRows.filter(row => {
                let matchesSearch = true;
                let matchesDate = true;

                // Apply search filter if term exists
                if (tableState.searchTerm) {
                    matchesSearch = Object.values(row).some(value =>
                        String(value).toLowerCase().includes(tableState.searchTerm))
                }

                // Apply date filter if dates are set
                if (tableState.fromDate || tableState.toDate) {
                    // Find the first date column
                    const dateColumn = Object.keys(row).find(key =>
                        row[key] instanceof Date &&
                        !['_element'].includes(key)
                    );

                    if (dateColumn) {
                        const rowDate = row[dateColumn];

                        if (tableState.fromDate && rowDate < tableState.fromDate) {
                            matchesDate = false;
                        }

                        if (tableState.toDate && rowDate > tableState.toDate) {
                            matchesDate = false;
                        }
                    } else {
                        // No date column found in this row
                        matchesDate = !(tableState.fromDate || tableState.toDate);
                    }
                }

                return matchesSearch && matchesDate;
            });
        }

        function renderTablePage(table) {
            const tableContainer = table.closest('.table-container');
            const tableId = tableContainer.id;
            const tableState = tableStates.get(tableId);

            // Hide all rows first
            table.querySelectorAll('tbody tr').forEach(row => {
                row.classList.remove('visible');
            });

            // Calculate which rows to show
            const startIdx = (tableState.currentPage - 1) * tableState.rowsPerPage;
            const endIdx = startIdx + tableState.rowsPerPage;
            const rowsToShow = tableState.filteredData.slice(startIdx, endIdx);

            // Show the filtered rows
            rowsToShow.forEach(row => {
                row._element.classList.add('visible');
            });
        }

        function updatePagination(table) {
            const tableContainer = table.closest('.table-container');
            const tableId = tableContainer.id;
            const tableState = tableStates.get(tableId);
            const paginationContainer = tableContainer.querySelector('.pagination');
            const summaryEl = paginationContainer.querySelector('.pagination-summary');
            const controlsEl = paginationContainer.querySelector('.pagination-controls');

            const totalRows = tableState.filteredData.length;
            const totalPages = Math.ceil(totalRows / tableState.rowsPerPage);

            // Update summary
            const startRow = (tableState.currentPage - 1) * tableState.rowsPerPage + 1;
            const endRow = Math.min(tableState.currentPage * tableState.rowsPerPage, totalRows);
            summaryEl.textContent = `Showing ${startRow}-${endRow} of ${totalRows} results`;

            // Clear existing controls
            controlsEl.innerHTML = '';

            // Previous button
            const prevButton = document.createElement('button');
            prevButton.textContent = 'Previous';
            prevButton.disabled = tableState.currentPage === 1;
            prevButton.addEventListener('click', () => {
                tableState.currentPage--;
                updatePagination(table);
                renderTablePage(table);
            });
            controlsEl.appendChild(prevButton);

            // Page numbers
            const maxVisiblePages = 5;
            let startPage = Math.max(1, tableState.currentPage - Math.floor(maxVisiblePages / 2));
            let endPage = Math.min(totalPages, startPage + maxVisiblePages - 1);

            // Adjust if we're at the end
            if (endPage - startPage + 1 < maxVisiblePages) {
                startPage = Math.max(1, endPage - maxVisiblePages + 1);
            }

            // Always show first page if not visible
            if (startPage > 1) {
                const firstPageButton = document.createElement('button');
                firstPageButton.textContent = '1';
                firstPageButton.addEventListener('click', () => {
                    tableState.currentPage = 1;
                    updatePagination(table);
                    renderTablePage(table);
                });
                controlsEl.appendChild(firstPageButton);

                if (startPage > 2) {
                    const ellipsis = document.createElement('span');
                    ellipsis.textContent = '...';
                    ellipsis.style.padding = '0 10px';
                    controlsEl.appendChild(ellipsis);
                }
            }

            // Visible page range
            for (let i = startPage; i <= endPage; i++) {
                const pageButton = document.createElement('button');
                pageButton.textContent = i;
                if (i === tableState.currentPage) {
                    pageButton.classList.add('active');
                }
                pageButton.addEventListener('click', () => {
                    tableState.currentPage = i;
                    updatePagination(table);
                    renderTablePage(table);
                });
                controlsEl.appendChild(pageButton);
            }

            // Always show last page if not visible
            if (endPage < totalPages) {
                if (endPage < totalPages - 1) {
                    const ellipsis = document.createElement('span');
                    ellipsis.textContent = '...';
                    ellipsis.style.padding = '0 10px';
                    controlsEl.appendChild(ellipsis);
                }

                const lastPageButton = document.createElement('button');
                lastPageButton.textContent = totalPages;
                lastPageButton.addEventListener('click', () => {
                    tableState.currentPage = totalPages;
                    updatePagination(table);
                    renderTablePage(table);
                });
                controlsEl.appendChild(lastPageButton);
            }

            // Next button
            const nextButton = document.createElement('button');
            nextButton.textContent = 'Next';
            nextButton.disabled = tableState.currentPage === totalPages || totalPages === 0;
            nextButton.addEventListener('click', () => {
                tableState.currentPage++;
                updatePagination(table);
                renderTablePage(table);
            });
            controlsEl.appendChild(nextButton);
        }

        function getReportTitle(button) {
            // Find the first class that isn't pdfdownload or exceldownload
            const classes = Array.from(button.classList).filter(cls =>
                !['pdfdownload', 'exceldownload'].includes(cls)
            );

            if (classes.length > 0) {
                // Convert class name to title case (e.g., "Monthlyrevenue" -> "Monthly Revenue")
                return classes[0]
                    .replace(/([A-Z])/g, ' $1')
                    .replace(/^./, str => str.toUpperCase())
                    .trim();
            }

            return 'Data Export';
        }

        function exportPDF(tableContainer, reportTitle) {
            const { jsPDF } = window.jspdf;
            const doc = new jsPDF();
            const table = tableContainer.querySelector('table');
            const tableState = tableStates.get(tableContainer.id);

            // Get headers (skip checkbox and view columns)
            const headers = Array.from(table.querySelectorAll('th:not(.checkbox-col):not(.view-col)'))
                .map(th => th.textContent.trim());

            // Get all filtered data (not just current page)
            const data = tableState.filteredData.map((row, index) => {
                const rowData = [];
                headers.forEach(header => {
                    if (row[header] instanceof Date) {
                        // Format date as DD/MM/YYYY for PDF
                        const date = row[header];
                        rowData.push(`${date.getDate().toString().padStart(2, '0')}/${(date.getMonth() + 1).toString().padStart(2, '0')}/${date.getFullYear()}`);
                    } else {
                        rowData.push(row[header] || '');
                    }
                });
                return rowData;
            });

            // Add report title with current date/time
            const now = new Date();
            const dateTimeString = [
                now.getDate().toString().padStart(2, '0'),
                (now.getMonth() + 1).toString().padStart(2, '0'),
                now.getFullYear()
            ].join('-') + ' ' + [
                now.getHours().toString().padStart(2, '0'),
                now.getMinutes().toString().padStart(2, '0'),
                now.getSeconds().toString().padStart(2, '0')
            ].join(':');

            // Set document properties
            doc.setProperties({
                title: reportTitle,
                subject: 'Exported table data',
                author: 'Table Export Tool',
                keywords: 'table, export, pdf',
                creator: 'Table Export Tool'
            });

            // Add title and date
            doc.setFontSize(16);
            doc.setTextColor(40, 40, 40);
            doc.setFont('helvetica', 'bold');
            doc.text(reportTitle, 14, 20);

            doc.setFontSize(10);
            doc.setTextColor(100, 100, 100);
            doc.setFont('helvetica', 'normal');
            doc.text(`Generated on: ${dateTimeString}`, 14, 27);

            // Add table with custom styling
            doc.autoTable({
                head: [headers],
                body: data,
                startY: 35,
                margin: { top: 30 },
                styles: {
                    font: 'helvetica',
                    fontSize: 9,
                    cellPadding: 4,
                    overflow: 'linebreak',
                    valign: 'middle',
                    halign: 'left',
                    fillColor: [255, 255, 255],
                    textColor: [40, 40, 40],
                    lineColor: [200, 200, 200],
                    lineWidth: 0.1
                },
                headStyles: {
                    fillColor: [255, 255, 255],
                    textColor: [40, 40, 40],
                    fontStyle: 'bold',
                    lineWidth: 0.2
                },
                alternateRowStyles: {
                    fillColor: [245, 245, 245]
                },
                columnStyles: {
                    // Center align date columns
                    ...headers.reduce((acc, header, idx) => {
                        const th = table.querySelectorAll('th:not(.checkbox-col):not(.view-col)')[idx];
                        if (th.classList.contains('date-col-align')) {
                            acc[idx] = { halign: 'center' };
                        }
                        return acc;
                    }, {})
                },
                didDrawPage: function (data) {
                    // Add footer with page numbers
                    const pageCount = doc.internal.getNumberOfPages();
                    doc.setFontSize(8);
                    doc.setTextColor(150, 150, 150);
                    for (let i = 1; i <= pageCount; i++) {
                        doc.setPage(i);
                        doc.text(
                            `Page ${i} of ${pageCount}`,
                            doc.internal.pageSize.width - 20,
                            doc.internal.pageSize.height - 10,
                            null,
                            null,
                            'right'
                        );
                    }
                }
            });

            // Save PDF
            doc.save(`${reportTitle.replace(/[^a-z0-9]/gi, '_')}_${dateTimeString.replace(/[: ]/g, '-')}.pdf`);
        }

        function exportExcel(tableContainer, reportTitle) {
            const table = tableContainer.querySelector('table');
            const tableState = tableStates.get(tableContainer.id);

            // Get headers (skip checkbox and view columns)
            const headers = Array.from(table.querySelectorAll('th:not(.checkbox-col):not(.view-col)'))
                .map(th => th.textContent.trim());

            // Get all filtered data (not just current page)
            const data = tableState.filteredData.map(row => {
                const rowData = {};
                headers.forEach(header => {
                    if (row[header] instanceof Date) {
                        // Format date as DD/MM/YYYY for Excel
                        const date = row[header];
                        rowData[header] = `${date.getDate().toString().padStart(2, '0')}/${(date.getMonth() + 1).toString().padStart(2, '0')}/${date.getFullYear()}`;
                    } else {
                        rowData[header] = row[header] || '';
                    }
                });
                return rowData;
            });

            // Create worksheet
            const ws = XLSX.utils.json_to_sheet(data);

            // Create workbook
            const wb = XLSX.utils.book_new();
            XLSX.utils.book_append_sheet(wb, ws, 'Data');

            // Save Excel file
            XLSX.writeFile(wb, `${reportTitle.replace(/[^a-z0-9]/gi, '_')}.xlsx`);
        }
