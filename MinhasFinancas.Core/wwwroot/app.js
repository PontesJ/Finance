// Lembra a posição da rolagem da tela inicial ao abrir um lançamento e voltar.
window.minhasFinancas = window.minhasFinancas || (function () {
    let homeY = 0;
    let installed = false;

    return {
        // Tema: <html data-theme="escuro|claro" data-accent="roxo|azul|..."> (as cores estão no app.css).
        aplicarTema: function (tema, cor) {
            const el = document.documentElement;
            el.setAttribute('data-theme', tema);
            el.setAttribute('data-accent', cor);
        },

        trackHomeScroll: function () {
            if (installed) return;
            installed = true;
            // Fase de captura: roda antes do Blazor trocar de página, enquanto a lista ainda está na tela.
            document.addEventListener('click', function (e) {
                if (document.querySelector('[data-home-list]') && e.target.closest('a')) {
                    homeY = window.scrollY;
                }
            }, true);
        },
        restoreHomeScroll: function () {
            window.scrollTo(0, homeY);
        },
        resetHomeScroll: function () {
            homeY = 0;
            window.scrollTo(0, 0);
        },

        // Campo de valor estilo caixa eletrônico: vírgula fixa, dígitos entram pela direita.
        // 200 → 2,00 · 1 → 0,01 · 30 → 0,30 · 4000 → 40,00
        // Roda no próprio campo, antes do Blazor (que escuta no documento) ler o valor.
        moneyMask: function (el) {
            if (!el || el._moneyMask) return;
            el._moneyMask = true;

            const toEnd = function () {
                const n = el.value.length;
                try { el.setSelectionRange(n, n); } catch (e) { }
            };

            el.addEventListener('input', function () {
                let d = el.value.replace(/\D/g, '').replace(/^0+/, '');
                if (d.length > 11) d = d.slice(0, 11);       // até 999.999.999,99
                if (d === '') { el.value = ''; return; }
                d = d.padStart(3, '0');
                const inteiro = d.slice(0, -2).replace(/\B(?=(\d{3})+(?!\d))/g, '.');
                el.value = inteiro + ',' + d.slice(-2);
                toEnd();
            });

            // O cursor fica sempre no fim: digitar acrescenta à direita, apagar tira o último dígito.
            el.addEventListener('focus', function () { setTimeout(toEnd, 0); });
            el.addEventListener('click', toEnd);
        }
    };
})();
