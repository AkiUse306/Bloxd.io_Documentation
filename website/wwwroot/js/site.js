// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

function initDocsSearch(searchSelector, itemSelector, sectionSelector) {
    const searchInput = document.querySelector(searchSelector);
    if (!searchInput) {
        return;
    }

    const items = Array.from(document.querySelectorAll(itemSelector));
    const sections = Array.from(document.querySelectorAll(sectionSelector));
    const summary = searchInput.closest('aside')?.querySelector('.docs-search-summary') || document.querySelector('.docs-search-summary');

    const updateSummary = (visibleCount, totalCount) => {
        if (!summary) return;
        if (!searchInput.value.trim()) {
            summary.textContent = 'Type to filter the documentation list.';
        } else {
            summary.textContent = `${visibleCount} of ${totalCount} pages match.`;
        }
    };

    const filterItems = () => {
        const query = searchInput.value.trim().toLowerCase();
        let visibleCount = 0;

        items.forEach(item => {
            const title = item.dataset.title || '';
            const section = item.dataset.section || '';
            const visible = !query || title.includes(query) || section.includes(query);
            item.classList.toggle('d-none', !visible);
            if (visible) visibleCount += 1;
        });

        sections.forEach(section => {
            const anyVisible = Array.from(section.querySelectorAll(itemSelector)).some(child => !child.classList.contains('d-none'));
            section.classList.toggle('d-none', !anyVisible);
        });

        updateSummary(visibleCount, items.length);
    };

    searchInput.addEventListener('input', filterItems);
    filterItems();
}

document.addEventListener('DOMContentLoaded', function () {
    initDocsSearch('#docsSearch', '.doc-page-item', '.section-container');
    initDocsSearch('#sidebarSearch', '.doc-sidebar-item', '.doc-sidebar-section');
});
