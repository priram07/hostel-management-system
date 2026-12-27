// Filter table rows or notice cards by search text and optional dropdown.
const searchBox = document.getElementById("searchBox");
const filterBox = document.getElementById("filterBox");
const dataRows = document.getElementById("dataRows");
const noResult = document.getElementById("noResult");

function filterRows() {
    const text = searchBox.value.trim().toLowerCase();
    const filter = filterBox ? filterBox.value : "";
    let visible = 0;

    for (const row of dataRows.children) {
        const searchData = row.dataset.search || "";
        const filterData = row.dataset.filter || "";
        const matchText = searchData.includes(text);
        const matchFilter = filter === "" || filterData === filter;

        row.hidden = !(matchText && matchFilter);
        if (!row.hidden) {
            visible++;
        }
    }

    noResult.hidden = visible > 0;
}

searchBox.addEventListener("input", filterRows);
if (filterBox) {
    filterBox.addEventListener("change", filterRows);
}

// Run once on load in case the browser restores previous input.
filterRows();
