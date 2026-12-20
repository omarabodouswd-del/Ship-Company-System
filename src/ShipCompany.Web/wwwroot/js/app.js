(() => {
    const shell = document.getElementById("appShell");
    const motionPreference = window.matchMedia("(prefers-reduced-motion: reduce)");
    document.querySelectorAll("[data-sidebar-toggle]").forEach(button => {
        button.setAttribute("aria-controls", "appSidebar");
        button.setAttribute("aria-expanded", String(shell?.classList.contains("sidebar-open") ?? false));
        button.addEventListener("click", () => {
            const isOpen = shell?.classList.toggle("sidebar-open") ?? false;
            button.setAttribute("aria-expanded", String(isOpen));
        });
    });

    document.querySelectorAll("[data-language-form]").forEach(form => {
        form.addEventListener("submit", () => {
            const returnUrl = form.querySelector("[name=\"returnUrl\"]");
            if (returnUrl) returnUrl.value = `${window.location.pathname}${window.location.search}${window.location.hash}`;
        });
    });

    const decimalTemplates = {
        number: document.body?.dataset.numberErrorTemplate || "The field {0} must be a number.",
        required: document.body?.dataset.numberRequiredTemplate || "The field {0} is required.",
        minimum: document.body?.dataset.numberMinimumTemplate || "The field {0} must be at least {1}.",
        maximum: document.body?.dataset.numberMaximumTemplate || "The field {0} must be no more than {1}.",
        step: document.body?.dataset.numberStepTemplate || "The field {0} must use increments of {1}."
    };
    const formatValidationMessage = (template, values) => template.replace(/\{(\d+)\}/g, (_, index) => values[Number(index)] ?? "");
    const parseLocaleDecimal = input => {
        let text = String(input).trim();
        if (!text) return null;
        text = Array.from(text, character => {
            const code = character.codePointAt(0);
            if (code >= 0x0660 && code <= 0x0669) return String(code - 0x0660);
            if (code >= 0x06f0 && code <= 0x06f9) return String(code - 0x06f0);
            if (character === "٫") return ".";
            if (character === "٬") return "";
            if (character === "−") return "-";
            return character;
        }).join("");

        const dotIndex = text.lastIndexOf(".");
        const commaIndex = text.lastIndexOf(",");
        const hasDot = dotIndex >= 0;
        const hasComma = commaIndex >= 0;
        let normalized;
        if (hasDot && hasComma) {
            const decimalIndex = Math.max(dotIndex, commaIndex);
            normalized = `${text.slice(0, decimalIndex).replace(/[.,]/g, "")}.${text.slice(decimalIndex + 1)}`;
        } else if (!hasDot && !hasComma) {
            normalized = text;
        } else {
            const separator = hasDot ? "." : ",";
            const groups = text.split(separator);
            if (groups.length === 2) {
                normalized = text.replace(separator, ".");
            } else {
                const first = groups[0].replace(/^[+-]/, "");
                if (!/^\d{1,3}$/.test(first) || groups.slice(1).some(group => !/^\d{3}$/.test(group))) return null;
                normalized = text.split(separator).join("");
            }
        }

        if (!/^[+-]?(?:\d+\.?\d*|\.\d+)$/.test(normalized)) return null;
        const value = Number(normalized);
        return Number.isFinite(value) ? { normalized, value } : null;
    };
    const decimalInputs = Array.from(document.querySelectorAll("input[data-decimal-input]"));
    const decimalForms = new Set();
    decimalInputs.forEach(input => {
        const form = input.form;
        if (form) decimalForms.add(form);
        const label = input.closest(".form-field")?.querySelector("label")?.textContent.trim() || input.name;
        const setError = message => {
            input.setCustomValidity(message);
            if (message) input.setAttribute("aria-invalid", "true");
            else input.removeAttribute("aria-invalid");
        };
        const validateDecimal = () => {
            setError("");
            if (!input.value.trim()) {
                if (input.required) setError(formatValidationMessage(decimalTemplates.required, [label]));
                return;
            }
            const parsed = parseLocaleDecimal(input.value);
            if (!parsed) {
                setError(formatValidationMessage(decimalTemplates.number, [label]));
                return;
            }
            const minimum = input.dataset.min === undefined ? null : parseLocaleDecimal(input.dataset.min);
            const maximum = input.dataset.max === undefined ? null : parseLocaleDecimal(input.dataset.max);
            if (minimum && parsed.value < minimum.value) {
                setError(formatValidationMessage(decimalTemplates.minimum, [label, input.dataset.min]));
                return;
            }
            if (maximum && parsed.value > maximum.value) {
                setError(formatValidationMessage(decimalTemplates.maximum, [label, input.dataset.max]));
                return;
            }
            const step = input.dataset.step === undefined || input.dataset.step === "any" ? null : parseLocaleDecimal(input.dataset.step);
            if (step && step.value > 0) {
                const base = minimum?.value ?? 0;
                const intervals = (parsed.value - base) / step.value;
                const distance = Math.abs(intervals - Math.round(intervals)) * step.value;
                if (distance > 0.0000001) {
                    setError(formatValidationMessage(decimalTemplates.step, [label, input.dataset.step]));
                }
            }
        };
        input.addEventListener("input", validateDecimal);
        input.addEventListener("change", validateDecimal);
        validateDecimal();
    });
    decimalForms.forEach(form => {
        const hint = document.body?.dataset.decimalInputHint || "";
        if (hint) {
            const helper = document.createElement("p");
            helper.className = "form-text decimal-input-hint";
            helper.textContent = hint;
            const actions = form.querySelector(".form-actions");
            const submitButton = form.querySelector('button[type="submit"], input[type="submit"]');
            if (actions) actions.before(helper);
            else if (submitButton) submitButton.before(helper);
            else form.append(helper);
        }
    });

    const sidebarLinks = Array.from(document.querySelectorAll(".sidebar-nav .nav-link"));
    const syncActiveNavigation = () => {
        const currentPath = (window.location.pathname.replace(/\/+$/, "") || "/").toLowerCase();
        const currentHash = window.location.hash;
        sidebarLinks.forEach(link => {
            link.classList.remove("active");
            link.removeAttribute("aria-current");
        });
        const findLink = requireHash => sidebarLinks.find(link => {
            const url = new URL(link.href, window.location.href);
            const path = (url.pathname.replace(/\/+$/, "") || "/").toLowerCase();
            return path === currentPath && (requireHash ? url.hash === currentHash : !url.hash);
        });
        const activeLink = (currentHash && findLink(true)) || findLink(false);
        if (activeLink) {
            activeLink.classList.add("active");
            activeLink.setAttribute("aria-current", currentHash && activeLink.hash ? "location" : "page");
        }
    };
    syncActiveNavigation();
    window.addEventListener("hashchange", syncActiveNavigation);

    const dismissAlert = alert => {
        if (!alert || alert.dataset.dismissing === "true") return;
        alert.dataset.dismissing = "true";
        alert.classList.add("alert-is-dismissing");
        window.setTimeout(() => alert.remove(), motionPreference.matches ? 0 : 190);
    };

    document.querySelectorAll("[data-dismiss-alert]").forEach(button => {
        button.addEventListener("click", () => dismissAlert(button.closest(".alert")));
    });

    document.querySelectorAll(".alert[data-auto-dismiss]").forEach(alert => {
        const delay = Number.parseInt(alert.dataset.autoDismiss || "", 10);
        if (Number.isFinite(delay) && delay > 0) window.setTimeout(() => dismissAlert(alert), delay);
    });

    document.querySelectorAll("form[data-confirm]").forEach(form => {
        form.addEventListener("submit", event => {
            const message = form.dataset.confirm || document.body?.dataset.confirmFallback || "";
            if (!window.confirm(message)) event.preventDefault();
        });
    });

    document.querySelectorAll("form[data-customer-type-form]").forEach(form => {
        const customerType = form.querySelector("[name=\"CustomerType\"]");
        const companyName = form.querySelector("[name=\"CompanyName\"]");
        if (!customerType || !companyName) return;
        const syncCompanyRequirement = () => {
            const isCompany = customerType.value === "Company";
            companyName.required = isCompany;
            companyName.setAttribute("aria-required", String(isCompany));
        };
        customerType.addEventListener("change", syncCompanyRequirement);
        syncCompanyRequirement();
    });

    document.querySelectorAll("details").forEach(details => {
        const summary = Array.from(details.children).find(child => child.tagName === "SUMMARY");
        if (!summary) return;

        summary.addEventListener("click", event => {
            if (!details.open) return;
            if (details.classList.contains("is-closing")) {
                event.preventDefault();
                return;
            }
            if (motionPreference.matches) return;
            event.preventDefault();
            details.classList.remove("is-opening");
            details.classList.add("is-closing");
            window.setTimeout(() => {
                details.open = false;
                details.classList.remove("is-closing");
            }, 160);
        });

        details.addEventListener("toggle", () => {
            if (!details.open) {
                details.classList.remove("is-opening", "is-closing");
                return;
            }
            if (motionPreference.matches) return;
            details.classList.remove("is-closing");
            details.classList.add("is-opening");
            window.setTimeout(() => details.classList.remove("is-opening"), 210);
        });
    });

    const validationMotionTimers = new WeakMap();
    document.querySelectorAll("form").forEach(form => {
        let validationCycleQueued = false;
        form.addEventListener("invalid", () => {
            if (validationCycleQueued) return;
            validationCycleQueued = true;
            window.setTimeout(() => { validationCycleQueued = false; }, 0);
            window.requestAnimationFrame(() => {
                if (motionPreference.matches) return;
                const summary = form.querySelector(".validation-summary-errors");
                const message = summary || Array.from(form.querySelectorAll("[data-claim-resolution-error], .field-validation-error"))
                    .find(element => !element.hidden && element.textContent.trim().length > 0);
                if (!message) return;
                message.classList.remove("validation-shake");
                window.requestAnimationFrame(() => {
                    message.classList.add("validation-shake");
                    window.clearTimeout(validationMotionTimers.get(message));
                    validationMotionTimers.set(message, window.setTimeout(() => {
                        message.classList.remove("validation-shake");
                        validationMotionTimers.delete(message);
                    }, 280));
                });
            });
        }, true);
    });

    const claimResolutionStatuses = new Set(["Approved", "Rejected", "Resolved"]);
    document.querySelectorAll("[data-claim-review-form]").forEach(form => {
        const decision = form.querySelector("[data-claim-decision]");
        const resolution = form.querySelector("[data-claim-resolution]");
        const requiredIndicator = form.querySelector("[data-claim-required-indicator]");
        const validationMessage = form.querySelector("[data-claim-resolution-error]");
        if (!decision || !resolution) return;

        let attemptedSubmit = false;
        const requiredMessage = document.body?.dataset.claimResolutionRequired || "";
        const syncResolutionRequirement = () => {
            const isRequired = claimResolutionStatuses.has(decision.value);
            const isBlank = resolution.value.trim().length === 0;
            const isInvalid = isRequired && isBlank;
            resolution.required = isRequired;
            resolution.setAttribute("aria-required", isRequired ? "true" : "false");
            resolution.setCustomValidity(isInvalid ? requiredMessage : "");
            if (requiredIndicator) requiredIndicator.hidden = !isRequired;
            if (validationMessage) validationMessage.hidden = !(attemptedSubmit && isInvalid);
            if (attemptedSubmit && isInvalid) resolution.setAttribute("aria-invalid", "true");
            else resolution.removeAttribute("aria-invalid");
            return !isInvalid;
        };

        decision.addEventListener("change", syncResolutionRequirement);
        resolution.addEventListener("input", syncResolutionRequirement);
        resolution.addEventListener("invalid", () => {
            attemptedSubmit = true;
            syncResolutionRequirement();
        });
        form.addEventListener("submit", event => {
            attemptedSubmit = true;
            if (!syncResolutionRequirement()) {
                event.preventDefault();
                resolution.focus();
                resolution.reportValidity();
            }
        });
        syncResolutionRequirement();
    });

    document.querySelectorAll("[data-print]").forEach(button => {
        button.addEventListener("click", () => window.print());
    });

    if (!window.Chart) return;

    const chartAnimationDurations = new WeakMap();
    window.addEventListener("beforeprint", () => {
        document.querySelectorAll("canvas[data-chart]").forEach(canvas => {
            const chart = window.Chart.getChart(canvas);
            if (!chart) return;
            chartAnimationDurations.set(chart, chart.options.animation.duration);
            chart.options.animation = { ...chart.options.animation, duration: 0 };
            chart.update("none");
        });
    });
    window.addEventListener("afterprint", () => {
        document.querySelectorAll("canvas[data-chart]").forEach(canvas => {
            const chart = window.Chart.getChart(canvas);
            if (!chart || !chartAnimationDurations.has(chart)) return;
            chart.options.animation = { ...chart.options.animation, duration: chartAnimationDurations.get(chart) };
            chartAnimationDurations.delete(chart);
        });
    });

    document.querySelectorAll("canvas[data-chart]").forEach(canvas => {
        if (canvas.dataset.initialized === "true") return;
        let labels = [];
        let values = [];
        try {
            labels = JSON.parse(canvas.dataset.labels || "[]");
            values = JSON.parse(canvas.dataset.values || "[]");
        } catch {
            return;
        }
        if (!Array.isArray(labels) || !Array.isArray(values) || labels.length === 0) return;
        const type = canvas.dataset.chartType || "bar";
        const isLine = type === "line";
        const isDoughnut = type === "doughnut";
        const colors = ["#0a9991", "#18364e", "#70c9bb", "#83a8bd", "#d7ab55", "#638aaf", "#b8ddd7", "#7b8c9c", "#9d6a67", "#28b9a9", "#c0a06a", "#617e8e"];
        new Chart(canvas, {
            type,
            data: {
                labels,
                datasets: [{
                    label: canvas.dataset.series || document.body?.dataset.chartFallback || "",
                    data: values,
                    backgroundColor: isDoughnut ? colors : "rgba(10, 153, 145, .78)",
                    borderColor: isDoughnut ? colors : "#087d78",
                    borderWidth: isLine ? 2 : 1,
                    borderRadius: isLine || isDoughnut ? 0 : 6,
                    tension: .3,
                    fill: isLine ? false : undefined
                }]
            },
            options: {
                locale: document.documentElement.lang || "en",
                animation: { duration: motionPreference.matches ? 0 : 420, easing: "easeOutQuart" },
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: isDoughnut, position: "bottom", rtl: document.documentElement.dir === "rtl", textDirection: document.documentElement.dir },
                    tooltip: { intersect: false, textDirection: document.documentElement.dir }
                },
                scales: isDoughnut ? {} : {
                    x: { grid: { display: false }, ticks: { color: "#627487", font: { size: 10 } } },
                    y: { beginAtZero: true, grid: { color: "#e7edf2" }, ticks: { color: "#627487", font: { size: 10 } } }
                }
            }
        });
        canvas.dataset.initialized = "true";
        canvas.classList.add("chart-is-ready");
    });
})();
