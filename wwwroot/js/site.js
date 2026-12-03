document.addEventListener('DOMContentLoaded', () => {
    const toggle = document.getElementById('menu-toggle');
    const sidebar = document.getElementById('sidebar');
    toggle?.addEventListener('click', () => {
        const open = sidebar.classList.toggle('open');
        toggle.setAttribute('aria-expanded', String(open));
    });
    document.addEventListener('keydown', event => {
        if (event.key === 'Escape') { sidebar?.classList.remove('open'); toggle?.setAttribute('aria-expanded', 'false'); }
    });
    document.querySelectorAll('[data-print]').forEach(button => button.addEventListener('click', () => window.print()));
    document.querySelectorAll('form[method="post"]').forEach(form => {
        form.addEventListener('submit', () => {
            // Server transactions and database constraints remain authoritative.
            form.querySelectorAll('button[type="submit"]').forEach(button => {
                button.disabled = true;
                button.dataset.originalText = button.textContent;
                button.textContent = 'Saving…';
            });
        });
    });
    window.addEventListener('pageshow', () => {
        document.querySelectorAll('button[data-original-text]').forEach(button => {
            button.disabled = false;
            button.textContent = button.dataset.originalText;
        });
    });
});
