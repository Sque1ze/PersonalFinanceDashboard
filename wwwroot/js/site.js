document.addEventListener('DOMContentLoaded', () => {
    const typeSelect = document.getElementById('transactionType');
    const categorySelect = document.getElementById('categorySelect');

    if (typeSelect && categorySelect) {
        typeSelect.addEventListener('change', async () => {
            const type = typeSelect.value;
            const response = await fetch(`/Transactions/GetCategoriesByType?type=${type}`);
            const categories = await response.json();

            categorySelect.innerHTML = '<option value="">Select category</option>';
            categories.forEach(category => {
                const option = document.createElement('option');
                option.value = category.id;
                option.textContent = category.name;
                categorySelect.appendChild(option);
            });
        });
    }
});
