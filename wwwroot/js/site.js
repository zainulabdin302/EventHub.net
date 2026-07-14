// ── Password visibility toggle ─────────────────────────────────
document.querySelectorAll('[data-toggle-password]').forEach(btn => {
    btn.addEventListener('click', () => {
        const selector = btn.getAttribute('data-toggle-password');
        // selector may be "#id" (CSS selector) or bare "id"
        const input = selector.startsWith('#')
            ? document.getElementById(selector.slice(1))
            : document.getElementById(selector);
        if (!input) return;
        const isPassword = input.type === 'password';
        input.type = isPassword ? 'text' : 'password';
        // Toggle icon — uses Font Awesome (loaded in _Layout)
        const icon = btn.querySelector('i');
        if (icon) {
            if (isPassword) {
                icon.classList.remove('fa-eye');
                icon.classList.add('fa-eye-slash');
            } else {
                icon.classList.remove('fa-eye-slash');
                icon.classList.add('fa-eye');
            }
        }
    });
});

// ── Password strength checker ──────────────────────────────────
const pwdInput = document.getElementById('Password');
if (pwdInput) {
    pwdInput.addEventListener('input', () => {
        const val = pwdInput.value;
        const checks = {
            'req-length': val.length >= 8,
            'req-upper':  /[A-Z]/.test(val),
            'req-lower':  /[a-z]/.test(val),
            'req-number': /[0-9]/.test(val),
        };
        for (const [id, met] of Object.entries(checks)) {
            const el = document.getElementById(id);
            if (!el) continue;
            el.classList.toggle('met', met);
            const icon = el.querySelector('i');
            if (icon) {
                icon.className = met ? 'bi bi-check-circle-fill' : 'bi bi-circle';
            }
        }
    });
}

// ── Auto-dismiss alerts ────────────────────────────────────────
document.querySelectorAll('.auto-dismiss').forEach(alert => {
    setTimeout(() => {
        alert.style.transition = 'opacity 0.5s';
        alert.style.opacity = '0';
        setTimeout(() => alert.remove(), 500);
    }, 4000);
});

// ── Animate elements on scroll ─────────────────────────────────
const observer = new IntersectionObserver(entries => {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            entry.target.classList.add('fade-in');
            observer.unobserve(entry.target);
        }
    });
}, { threshold: 0.1 });

document.querySelectorAll('.animate-on-scroll').forEach(el => observer.observe(el));
