(function () {
    var sidebar = document.getElementById('app-sidebar');
    var toggle = document.getElementById('sidebar-toggle');

    function isDesktop() {
        return window.matchMedia('(min-width: 992px)').matches;
    }

    function syncToggleState(open) {
        if (!toggle) {
            return;
        }
        toggle.setAttribute('aria-expanded', open ? 'true' : 'false');
    }

    if (sidebar && toggle) {
        syncToggleState(isDesktop());
        toggle.addEventListener('click', function () {
            if (isDesktop()) {
                var collapsed = sidebar.classList.toggle('is-collapsed');
                syncToggleState(!collapsed);
            } else {
                var open = sidebar.classList.toggle('is-open');
                syncToggleState(open);
            }
        });
        document.addEventListener('keydown', function (event) {
            if (event.key === 'Escape') {
                sidebar.classList.remove('is-open');
                syncToggleState(isDesktop());
            }
        });
    }

    var navLinks = document.querySelectorAll('.sidebar-link');
    Array.prototype.forEach.call(navLinks, function (link) {
        link.addEventListener('click', function () {
            if (!isDesktop() && sidebar) {
                sidebar.classList.remove('is-open');
                syncToggleState(false);
            }
        });
    });

    Array.prototype.forEach.call(document.querySelectorAll('[data-auto-dismiss]'), function (alert) {
        var delay = parseInt(alert.getAttribute('data-auto-dismiss'), 10);
        if (!isNaN(delay) && delay > 0) {
            window.setTimeout(function () {
                if (alert.parentNode) {
                    alert.parentNode.removeChild(alert);
                }
            }, delay);
        }
    });

    Array.prototype.forEach.call(document.querySelectorAll('[data-alert-dismiss]'), function (button) {
        button.addEventListener('click', function () {
            var alert = button.closest('.alert');
            if (alert && alert.parentNode) {
                alert.parentNode.removeChild(alert);
            }
        });
    });

    document.addEventListener('click', function (event) {
        var target = event.target.closest('[data-confirm]');
        if (!target) {
            return;
        }
        var message = target.getAttribute('data-confirm') || 'Continue with this action?';
        if (!window.confirm(message)) {
            event.preventDefault();
            event.stopPropagation();
        }
    });

    document.addEventListener('submit', function (event) {
        var form = event.target;
        if (form.hasAttribute && form.hasAttribute('data-confirm')) {
            var message = form.getAttribute('data-confirm') || 'Continue with this action?';
            if (!window.confirm(message)) {
                event.preventDefault();
                return;
            }
        }
        if (form.hasAttribute && form.hasAttribute('data-loading-form')) {
            Array.prototype.forEach.call(form.querySelectorAll('button[type="submit"]'), function (button) {
                button.disabled = true;
                button.classList.add('is-loading');
            });
        }
    });

    Array.prototype.forEach.call(document.querySelectorAll('[data-print]'), function (button) {
        button.addEventListener('click', function (event) {
            event.preventDefault();
            window.print();
        });
    });

    Array.prototype.forEach.call(document.querySelectorAll('[data-table-filter]'), function (input) {
        var tableId = input.getAttribute('data-table-filter');
        var table = document.getElementById(tableId);
        if (!table) {
            return;
        }
        input.addEventListener('input', function () {
            var query = input.value.trim().toLowerCase();
            Array.prototype.forEach.call(table.querySelectorAll('tbody tr'), function (row) {
                var text = row.textContent.toLowerCase();
                row.style.display = (!query || text.indexOf(query) !== -1) ? '' : 'none';
            });
        });
    });

    Array.prototype.forEach.call(document.querySelectorAll('[data-chart]'), function (host) {
        try {
            if (typeof Chart === 'undefined') {
                return;
            }
            var canvas = host.querySelector('canvas');
            if (!canvas) {
                return;
            }
            var raw = host.getAttribute('data-chart');
            if (!raw) {
                return;
            }
            var payload = JSON.parse(raw);
            if (!payload || !Array.isArray(payload.labels) || !Array.isArray(payload.values) || payload.labels.length === 0 || payload.values.length === 0) {
                return;
            }
            var isLine = payload.type === 'line';
            new Chart(canvas, {
                type: payload.type || 'bar',
                data: {
                    labels: payload.labels,
                    datasets: [{
                        label: payload.valueLabel || '',
                        data: payload.values,
                        backgroundColor: isLine ? 'rgba(0, 210, 230, 0.15)' : 'rgba(0, 210, 230, 0.55)',
                        borderColor: 'rgba(0, 240, 255, 0.95)',
                        borderWidth: isLine ? 2 : 0,
                        tension: 0.3,
                        fill: isLine
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            display: true,
                            position: 'bottom',
                            labels: {
                                color: '#8fa3b8'
                            }
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            grid: {
                                color: 'rgba(148, 197, 233, 0.12)'
                            },
                            ticks: {
                                color: '#8fa3b8'
                            }
                        },
                        x: {
                            grid: {
                                color: 'rgba(148, 197, 233, 0.08)'
                            },
                            ticks: {
                                color: '#8fa3b8'
                            }
                        }
                    }
                }
            });
        } catch (error) {
            return;
        }
    });
})();

(function () {
    function wireMenu(toggleSelector, menuSelector) {
        var toggle = document.querySelector(toggleSelector);
        var menu = document.querySelector(menuSelector);
        if (!toggle || !menu) {
            return;
        }

        function close() {
            if (!menu.hidden) {
                menu.hidden = true;
                toggle.setAttribute('aria-expanded', 'false');
            }
        }

        toggle.addEventListener('click', function () {
            var opening = menu.hidden;
            menu.hidden = !opening;
            toggle.setAttribute('aria-expanded', opening ? 'true' : 'false');
        });
        document.addEventListener('click', function (event) {
            if (!menu.hidden && !menu.contains(event.target) && !toggle.contains(event.target)) {
                close();
            }
        });
        document.addEventListener('keydown', function (event) {
            if (event.key === 'Escape') {
                close();
            }
        });
    }

    wireMenu('[data-bell-toggle]', '[data-bell-menu]');
    wireMenu('[data-quick-toggle]', '[data-quick-menu]');

    var filterFocus = document.querySelector('[data-filter-focus]');
    if (filterFocus) {
        filterFocus.addEventListener('click', function () {
            var target = document.querySelector('.table-filter-input, .filter-bar .form-control, [data-table-filter]');
            if (target) {
                target.focus();
            }
        });
    }

    Array.prototype.forEach.call(document.querySelectorAll('[data-progress]'), function (bar) {
        bar.style.width = bar.getAttribute('data-progress') + '%';
    });

    var searchInput = document.querySelector('[data-topbar-search]');
    if (searchInput) {
        document.addEventListener('keydown', function (event) {
            if ((event.ctrlKey || event.metaKey) && (event.key === 'k' || event.key === 'K')) {
                event.preventDefault();
                searchInput.focus();
            }
        });
    }

    document.querySelectorAll('[data-toast-stack] .toast-item').forEach(function (toast) {
        window.setTimeout(function () {
            toast.classList.add('is-leaving');
            window.setTimeout(function () {
                toast.remove();
            }, 500);
        }, 4000);
    });
})();
