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
                form.dispatchEvent(new Event("change", { bubbles: true }));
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
                form.dispatchEvent(new Event("change", { bubbles: true }));
            });
        }
    }

    function setupQuickCreate() {
        const triggers = document.querySelectorAll("[data-quick-open]");
        const fallbacks = document.querySelectorAll("[data-quick-fallback]");
        if (!triggers.length && !fallbacks.length) return;

        let activeTrigger = null;
        let formDirty = false;
        const mainForm = document.querySelector("form[data-related-form]");
        const status = document.querySelector("[data-quick-status]");

        if (mainForm) {
            mainForm.addEventListener("input", function () { formDirty = true; });
            mainForm.addEventListener("change", function () { formDirty = true; });
            mainForm.addEventListener("submit", function (event) {
                if (mainForm.dataset.submitting === "true") {
                    event.preventDefault();
                    return;
                }
                if (window.jQuery && window.jQuery.validator && !window.jQuery(mainForm).valid()) {
                    formDirty = true;
                    return;
                }
                formDirty = false;
                mainForm.dataset.submitting = "true";
                mainForm.querySelectorAll('button[type="submit"]').forEach(function (button) { button.disabled = true; });
            });
            window.addEventListener("beforeunload", function (event) {
                if (!formDirty || mainForm.dataset.submitting === "true") return;
                event.preventDefault();
                event.returnValue = "";
            });
        }

        fallbacks.forEach(function (link) {
            link.addEventListener("click", function (event) {
                if (formDirty) {
                    if (!window.confirm("Tienes cambios sin guardar. ¿Quieres abandonar este formulario?")) {
                        event.preventDefault();
                    } else {
                        formDirty = false;
                    }
                }
            });
        });

        if (!window.bootstrap || !window.bootstrap.Modal) return;

        function clearErrors(form) {
            form.querySelectorAll("[data-quick-error-for]").forEach(function (error) { error.textContent = ""; });
            const summary = form.querySelector("[data-quick-errors]");
            summary.textContent = "";
            summary.hidden = true;
        }

        function showErrors(form, errors) {
            clearErrors(form);
            const summary = form.querySelector("[data-quick-errors]");
            const unmatched = [];
            Object.entries(errors || {}).forEach(function (entry) {
                const key = entry[0].split(".").pop();
                const messages = Array.isArray(entry[1]) ? entry[1] : [String(entry[1])];
                const target = form.querySelector('[data-quick-error-for="' + key + '"]');
                if (target) target.textContent = messages.join(" ");
                else unmatched.push.apply(unmatched, messages);
            });
            if (!Object.keys(errors || {}).length) unmatched.push("No fue posible guardar. Revisa los datos e intenta nuevamente.");
            if (unmatched.length) {
                summary.textContent = unmatched.join(" ");
                summary.hidden = false;
            }
        }

        function findTarget(entity) {
            if (activeTrigger) {
                const field = activeTrigger.closest("[data-related-field]");
                const local = field && field.querySelector('[data-related-entity="' + entity + '"]');
                if (local) return local;
            }
            const selects = Array.from(document.querySelectorAll('[data-related-entity="' + entity + '"]'));
            const empty = selects.find(function (select) { return !select.value || select.value === "0"; });
            if (empty) return empty;
            if (entity === "product") {
                const addButton = document.querySelector(".items-container + .add-item");
                if (addButton) {
                    addButton.click();
                    const updated = document.querySelectorAll('[data-related-entity="product"]');
                    return updated[updated.length - 1] || null;
                }
            }
            return selects[0] || null;
        }

        function addOption(select, result) {
            let option = Array.from(select.options).find(function (item) { return item.value === String(result.id); });
            if (!option) {
                option = new Option(result.text, String(result.id), false, false);
                select.add(option);
            }
            if (result.precio !== undefined) option.dataset.price = String(result.precio);
            return option;
        }

        function applyResult(entity, result) {
            const selects = document.querySelectorAll('[data-related-entity="' + entity + '"]');
            selects.forEach(function (select) { addOption(select, result); });
            const target = findTarget(entity);
            if (!target) return;
            target.value = String(result.id);
            if (entity === "product" && result.precio !== undefined) {
                const row = target.closest(".item-row");
                const price = row && row.querySelector(".precio-unitario");
                if (price) price.value = result.precio;
            }
            target.dispatchEvent(new Event("change", { bubbles: true }));
            formDirty = true;
        }

        triggers.forEach(function (trigger) {
            const modal = document.querySelector(trigger.dataset.quickOpen);
            if (!modal) return;
            trigger.hidden = false;
            const fallback = trigger.parentElement && trigger.parentElement.querySelector("[data-quick-fallback]");
            if (fallback) fallback.hidden = true;
            trigger.addEventListener("click", function () {
                activeTrigger = trigger;
                clearErrors(modal.querySelector("form"));
                window.bootstrap.Modal.getOrCreateInstance(modal).show();
            });
            modal.addEventListener("shown.bs.modal", function () {
                const firstField = modal.querySelector("input:not([type='hidden']), select, textarea");
                if (firstField) firstField.focus();
            });
            modal.addEventListener("hidden.bs.modal", function () {
                if (activeTrigger) activeTrigger.focus();
            });
        });

        document.addEventListener("change", function (event) {
            const select = event.target.closest('[data-related-entity="product"]');
            if (!select) return;
            const option = select.selectedOptions[0];
            if (!option || option.dataset.price === undefined) return;
            const row = select.closest(".item-row");
            const price = row && row.querySelector(".precio-unitario");
            if (price) price.value = option.dataset.price;
        });

        document.querySelectorAll("form[data-quick-create]").forEach(function (form) {
            form.addEventListener("submit", async function (event) {
                event.preventDefault();
                if (form.dataset.submitting === "true") return;
                clearErrors(form);
                if (!form.checkValidity()) {
                    form.reportValidity();
                    return;
                }

                const submit = form.querySelector('button[type="submit"]');
                const label = submit.querySelector("[data-submit-label]");
                const originalLabel = label.textContent;
                form.dataset.submitting = "true";
                submit.disabled = true;
                label.textContent = "Guardando…";

                try {
                    const response = await fetch(form.action, {
                        method: "POST",
                        body: new FormData(form),
                        headers: { "X-Requested-With": "XMLHttpRequest", "Accept": "application/json" },
                        credentials: "same-origin"
                    });
                    const result = await response.json().catch(function () { return {}; });
                    const contentType = response.headers.get("content-type") || "";
                    if (response.redirected || !contentType.includes("json")) {
                        throw new Error("Unexpected response");
                    }
                    if (!response.ok) {
                        showErrors(form, result.errors);
                        return;
                    }
                    if (!Number.isInteger(result.id) || result.id <= 0 || typeof result.text !== "string" || typeof result.nombre !== "string") {
                        throw new Error("Invalid response");
                    }

                    applyResult(form.dataset.quickCreate, result);
                    form.reset();
                    window.bootstrap.Modal.getInstance(form.closest(".modal")).hide();
                    if (status) {
                        status.textContent = result.nombre + " se agregó y quedó seleccionado.";
                        window.setTimeout(function () { status.textContent = ""; }, 4000);
                    }
                } catch {
                    showErrors(form, { "": ["No se pudo conectar con el servidor. Intenta nuevamente."] });
                    const fallback = activeTrigger && activeTrigger.parentElement.querySelector("[data-quick-fallback]");
                    if (fallback) fallback.hidden = false;
                } finally {
                    form.dataset.submitting = "false";
                    submit.disabled = false;
                    label.textContent = originalLabel;
                }
            });
        });
    }

    document.addEventListener("DOMContentLoaded", function () {
        document.querySelectorAll(".items-container").forEach(setupItemRows);
        setupQuickCreate();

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
