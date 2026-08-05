// Líneas de producto dinámicas para los formularios de Pedido y Cotización.
// Permite agregar y quitar filas de ítems re-indexando los nombres para que el
// model binder de ASP.NET Core los reciba como una colección contigua (Items[0], Items[1], ...).
(function () {
    "use strict";

    function reindex(container) {
        const rows = container.querySelectorAll(".item-row");
        rows.forEach(function (row, index) {
            row.querySelectorAll("input, select, textarea, span, label").forEach(function (el) {
                ["name", "id", "for", "data-valmsg-for"].forEach(function (attr) {
                    const value = el.getAttribute(attr);
                    if (value) {
                        el.setAttribute(attr, value.replace(/([A-Za-z]+)(\[|_)\d+(\]|__)/, "$1$2" + index + "$3"));
                    }
                });
            });
        });
    }

    function reparseValidation(form) {
        if (window.jQuery && window.jQuery.validator && window.jQuery.validator.unobtrusive) {
            const $form = window.jQuery(form);
            $form.removeData("validator").removeData("unobtrusiveValidation");
            window.jQuery.validator.unobtrusive.parse(form);
        }
    }

    function setupItemRows(container) {
        const form = container.closest("form");
        const addButton = form.querySelector(".add-item");

        function bindRemove(row) {
            const removeButton = row.querySelector(".remove-item");
            if (!removeButton) return;
            removeButton.addEventListener("click", function () {
                if (container.querySelectorAll(".item-row").length <= 1) {
                    return; // Mantener al menos una fila.
                }
                row.remove();
                reindex(container);
            });
        }

        container.querySelectorAll(".item-row").forEach(bindRemove);

        if (addButton) {
            addButton.addEventListener("click", function () {
                const rows = container.querySelectorAll(".item-row");
                const template = rows[rows.length - 1];
                const clone = template.cloneNode(true);

                clone.querySelectorAll("input").forEach(function (input) {
                    if (input.type !== "hidden") {
                        input.value = "";
                    } else {
                        input.value = "0";
                    }
                });
                clone.querySelectorAll("select").forEach(function (select) {
                    select.selectedIndex = 0;
                });
                clone.querySelectorAll("span[data-valmsg-for]").forEach(function (span) {
                    span.textContent = "";
                });

                container.appendChild(clone);
                reindex(container);
                bindRemove(clone);
                reparseValidation(form);
            });
        }
    }

    document.addEventListener("DOMContentLoaded", function () {
        document.querySelectorAll(".items-container").forEach(setupItemRows);

        const menuToggle = document.querySelector(".mobile-menu-toggle");
        const sidebar = document.querySelector(".app-sidebar");
        const backdrop = document.querySelector(".mobile-menu-backdrop");
        if (menuToggle && sidebar && backdrop) {
            function setMenu(open) {
                sidebar.classList.toggle("is-open", open);
                backdrop.classList.toggle("is-visible", open);
                document.body.classList.toggle("mobile-menu-open", open);
                menuToggle.setAttribute("aria-expanded", String(open));
                menuToggle.setAttribute("aria-label", open ? "Cerrar menú de navegación" : "Abrir menú de navegación");
            }

            menuToggle.addEventListener("click", function () {
                setMenu(!sidebar.classList.contains("is-open"));
            });
            backdrop.addEventListener("click", function () { setMenu(false); });
            sidebar.querySelectorAll("a").forEach(function (link) {
                link.addEventListener("click", function () { setMenu(false); });
            });
            document.addEventListener("keydown", function (event) {
                if (event.key === "Escape" && sidebar.classList.contains("is-open")) {
                    setMenu(false);
                    menuToggle.focus();
                }
            });
        }

        const accountToggle = document.querySelector(".account-menu-toggle");
        const accountPanel = document.querySelector(".account-menu-panel");
        if (accountToggle && accountPanel) {
            function setAccountMenu(open) {
                accountPanel.hidden = !open;
                accountToggle.setAttribute("aria-expanded", String(open));
            }
            accountToggle.addEventListener("click", function () {
                setAccountMenu(accountPanel.hidden);
            });
            document.addEventListener("click", function (event) {
                if (!event.target.closest(".account-menu")) setAccountMenu(false);
            });
            document.addEventListener("keydown", function (event) {
                if (event.key === "Escape" && !accountPanel.hidden) {
                    setAccountMenu(false);
                    accountToggle.focus();
                }
            });
        }

        document.querySelectorAll("[data-password-toggle]").forEach(function (button) {
            button.addEventListener("click", function () {
                const field = button.closest(".password-field");
                const input = field && field.querySelector("[data-password-input]");
                if (!input) return;
                const visible = input.type === "text";
                input.type = visible ? "password" : "text";
                button.textContent = visible ? "Mostrar" : "Ocultar";
                button.setAttribute("aria-label", visible ? "Mostrar contraseña" : "Ocultar contraseña");
                button.setAttribute("aria-pressed", String(!visible));
            });
        });

        document.querySelectorAll("form[data-submit-state]").forEach(function (form) {
            form.addEventListener("submit", function () {
                if (form.checkValidity()) form.classList.add("is-submitting");
            });
        });

        document.querySelectorAll(".alert[role='alert']").forEach(function (alert) {
            if (alert.querySelector(".alert-close")) return;
            const close = document.createElement("button");
            close.type = "button";
            close.className = "alert-close";
            close.setAttribute("aria-label", "Cerrar mensaje");
            close.textContent = "×";
            close.addEventListener("click", function () { alert.remove(); });
            alert.appendChild(close);
        });

        document.querySelectorAll("[data-history-back]").forEach(function (button) {
            button.addEventListener("click", function () { window.history.back(); });
        });
    });
})();
