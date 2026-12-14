const equipment = [
    { name: "Kamera", photo: "images/kamera.png", category: "Media", location: "Room A" },
    { name: "Mikrofon", photo: "images/mikrofon.png", category: "Media", location: "Room B" },
    { name: "Spade", photo: "images/spade.png", category: "Tools", location: "Storage" },
    { name: "Tält", photo: "images/talt.png", category: "Outdoor", location: "Storage" }
];

const form = document.querySelector("#filters");
const list = document.querySelector("#equipment");
const result = document.querySelector("#result");

equipment.sort((a, b) => a.name.localeCompare(b.name, "sv"));

function showEquipment(name, category, location) {
    list.replaceChildren();

    for (const item of equipment) {
        if (!item.name.toLowerCase().includes(name)) continue;
        if (category && item.category !== category) continue;
        if (!item.location.toLowerCase().includes(location)) continue;

        const row = document.createElement("li");
        const photo = document.createElement("img");
        photo.className = "photo";
        photo.src = item.photo;
        photo.alt = item.name;

        const tag = document.createElement("span");
        tag.textContent = item.category;
        const title = document.createElement("h3");
        title.textContent = item.name;
        const place = document.createElement("p");
        place.textContent = "Location: " + item.location;

        row.append(photo, tag, title, place);
        list.append(row);
    }

    const count = list.children.length;
    result.textContent = count ? "Equipment found: " + count : "No results found. Try clearing the filters.";
}

// The catalog also supports direct links such as ?name=kam&category=Media.
const query = new URLSearchParams(window.location.search);
const nameFilter = query.get("name") || "";
const categoryFilter = query.get("category") || "";
const locationFilter = query.get("location") || "";

if (form) {
    form.elements.namedItem("name").value = nameFilter;
    form.elements.namedItem("category").value = categoryFilter;
    form.elements.namedItem("location").value = locationFilter;

    form.addEventListener("submit", event => {
        event.preventDefault();
        const fields = new FormData(form);
        showEquipment(fields.get("name").trim().toLowerCase(), fields.get("category"),
            fields.get("location").trim().toLowerCase());
    });

    form.addEventListener("reset", () => {
        showEquipment("", "", "");
        if (location.protocol !== "file:") history.replaceState(null, "", location.pathname);
    });
}

showEquipment(nameFilter.trim().toLowerCase(), categoryFilter, locationFilter.trim().toLowerCase());
