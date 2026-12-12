(function () {
    "use strict";

    const root = document.body.dataset.root || "";
    const searchInput = document.querySelector("#gs");
    const searchResults = document.querySelector("#dd");
    function searchCards(query) {
        return fetch("/connection/api/cards/search?q=" + encodeURIComponent(query))
            .then(response => {
                if (!response.ok) throw new Error("Ошибка поиска");
                return response.json();
            });
    }
    function escapeHtml(value) {
        return String(value ?? "").replace(/[&<>"']/g, char => ({
            "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
        })[char]);
    }
    if (searchInput && searchResults) {
        let timer;

        searchInput.addEventListener("input", () => {
            clearTimeout(timer);
            const query = searchInput.value.trim();

            if (!query) {
                searchResults.classList.remove("o");
                searchResults.innerHTML = "";
                return;
            }

            timer = setTimeout(() => {
                searchCards(query).then(cards => {
                    searchResults.innerHTML = cards.length
                        ? cards.map(card =>
                            `<a class="search-result" href="${root}${escapeHtml(card.url)}">
                                <span><b>${escapeHtml(card.name)}</b>
                                <small>${escapeHtml(card.set)} · ${escapeHtml(card.level)}</small></span>
                             </a>`
                        ).join("")
                        : "<p>Ничего не найдено</p>";

                    searchResults.classList.add("o");
                }).catch(() => {
                    searchResults.textContent = "Не удалось выполнить поиск. Попробуйте ещё раз.";
                    searchResults.classList.add("o");
                });
            }, 150);
        });

        document.addEventListener("click", event => {
            if (!event.target.closest(".sb")) searchResults.classList.remove("o");
        });
    }
    const filterForm = document.querySelector("#cf");
    if (filterForm) {
        let cards = [...document.querySelectorAll("#cl .it")];
        const list = document.querySelector("#cl");
        const setColors = {
            "Город": "#5CC8F2", "Дом с привидениями": "#FFA45B",
            "Замок": "#8EA2FF", "Затонувший корабль": "#C79BFF",
            "Киностудия": "#6FD88F", "Космос": "#FF7A92",
            "Луна-парк": "#FFD23F", "Робот": "#B7C0C7"
        };

        function renderDatabaseCard(card) {
            const item = document.createElement("a");
            item.className = "it";
            item.href = root + card.url;
            item.dataset.cat = card.category || "";
            item.dataset.level = card.level || "";
            item.dataset.name = (card.name || "").toLowerCase();
            item.dataset.power = card.power || "";
            item.dataset.rarity = card.rarity || "";
            item.dataset.set = card.set || "";
            item.dataset.text = (card.text || "").toLowerCase();
            const image = document.createElement("img");
            image.loading = "lazy";
            image.src = root + (card.image || "");
            image.alt = card.name || "";
            const name = document.createElement("b");
            name.textContent = card.name || "";
            const tags = document.createElement("span");
            const setTag = document.createElement("span");
            setTag.className = "tag";
            setTag.style.background = setColors[card.set] || "#9AA4B2";
            setTag.textContent = card.set || "Без набора";
            const levelTag = document.createElement("span");
            levelTag.className = "tag gr";
            levelTag.textContent = `${card.level || "—"} · ${card.power || "—"}`;
            tags.append(setTag, levelTag);
            item.append(image, name, tags);
            if (card.rarity) {
                const rarity = document.createElement("small");
                rarity.textContent = card.rarity;
                item.append(rarity);
            }
            return item;
        }

        fetch("/connection/api/cards/list")
            .then(response => {
                if (!response.ok) throw new Error("Не удалось загрузить каталог");
                return response.json();
            })
            .then(data => {
                list.replaceChildren(...data.map(renderDatabaseCard));
                cards = [...list.querySelectorAll(".it")];
                applyFilters();
            })
            .catch(() => applyFilters());

        function applyFilters() {
            const values = new FormData(filterForm);
            const query = (values.get("q") || "").trim().toLowerCase();
            let visibleCount = 0;

            cards.forEach(item => {
                const matches =
                    (!query || item.dataset.name.includes(query) || (item.dataset.text || "").includes(query)) &&
                    (!values.get("set") || item.dataset.set === values.get("set")) &&
                    (!values.get("level") || item.dataset.level === values.get("level")) &&
                    (!values.get("rarity") || item.dataset.rarity === values.get("rarity")) &&
                    (!values.get("power") || item.dataset.power === values.get("power")) &&
                    (!values.get("cat") || item.dataset.cat === values.get("cat"));

                item.hidden = !matches;
                if (matches) visibleCount++;
            });

            const sort = values.get("sort");
            cards.sort((a, b) => {
                if (sort === "p") return (Number(a.dataset.power) || 99) - (Number(b.dataset.power) || 99);
                if (sort === "t") return a.dataset.set.localeCompare(b.dataset.set, "ru");
                return a.dataset.name.localeCompare(b.dataset.name, "ru");
            }).forEach(item => document.querySelector("#cl").appendChild(item));

            document.querySelector("#cc").textContent =
                `Показано карт: ${visibleCount} из ${cards.length}.`;

            const emptyMessage = document.querySelector("#empty");
            if (emptyMessage) emptyMessage.hidden = visibleCount > 0;
        }
        new URLSearchParams(location.search).forEach((value, name) => {
            if (filterForm.elements[name]) filterForm.elements[name].value = value;
        });

        filterForm.addEventListener("input", applyFilters);
        filterForm.addEventListener("submit", event => {
            event.preventDefault();
            applyFilters();
        });
    }
})();
