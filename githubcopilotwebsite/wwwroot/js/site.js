document.addEventListener('DOMContentLoaded', () => {
    const sidebar = document.querySelector('#appSidebar');
    const backdrop = document.querySelector('.sidebar-backdrop');
    const openers = document.querySelectorAll('[data-sidebar-open]');
    const closers = document.querySelectorAll('[data-sidebar-close]');

    const closeSidebar = () => {
        sidebar?.classList.remove('is-open');
        backdrop?.classList.remove('is-visible');
    };

    openers.forEach(button => button.addEventListener('click', () => {
        sidebar?.classList.add('is-open');
        backdrop?.classList.add('is-visible');
    }));
    closers.forEach(button => button.addEventListener('click', closeSidebar));

    const path = window.location.pathname.toLowerCase();
    document.querySelectorAll('.sidebar-link').forEach(link => {
        const controller = link.dataset.navController?.toLowerCase();
        const action = link.dataset.navAction?.toLowerCase();
        if ((controller && path.includes(`/${controller}`)) || (action && path.includes(`/${action}`))) {
            link.classList.add('active');
        }
    });

    document.querySelectorAll('[data-table-filter]').forEach(input => {
        const tableSelector = input.dataset.tableFilter;
        const table = document.querySelector(tableSelector);
        input.addEventListener('input', () => {
            const query = input.value.toLowerCase().trim();
            table?.querySelectorAll('tbody tr').forEach(row => {
                row.classList.toggle('d-none', query.length > 0 && !row.textContent.toLowerCase().includes(query));
            });
        });
    });
});
