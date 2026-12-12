(() => {
    const campoFiltro = document.getElementById("filtroGeral");
    if (!campoFiltro) return;

    const filtrarTabela = (idTabela, termo) => {
        const tabela = document.getElementById(idTabela);
        if (!tabela) return;
        const linhas = tabela.querySelectorAll("tbody tr");
        linhas.forEach((tr) => {
            const texto = tr.textContent.toLowerCase();
            tr.style.display = texto.includes(termo) ? "" : "none";
        });
    };

    campoFiltro.addEventListener("input", (e) => {
        const termo = e.target.value.trim().toLowerCase();
        filtrarTabela("tabelaClientes", termo);
        filtrarTabela("tabelaFornecedores", termo);
    });
})();
