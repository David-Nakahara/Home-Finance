import { useState, useEffect } from "react";
import type { Pessoa, Transacao } from "../Types";
import { listarPessoas, listarTransacoes, criarTransacao } from "../api";

export function CadastroTransacao() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [transacoes, setTransacoes] = useState<Transacao[]>([]);
  const [descricao, setDescricao] = useState("");
  const [valor, setValor] = useState("");
  const [tipo, setTipo] = useState<0 | 1>(0); // 0 = Despesa, 1 = Receita
  const [pessoaId, setPessoaId] = useState("");
  const [erro, setErro] = useState<string | null>(null);

  async function carregarDados() {
    const [pessoasData, transacoesData] = await Promise.all([
      listarPessoas(),
      listarTransacoes(),
    ]);
    setPessoas(pessoasData);
    setTransacoes(transacoesData);
  }

  useEffect(() => {
    carregarDados();
  }, []);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setErro(null);

    if (!descricao.trim() || valor === "" || pessoaId === "") return;

    const resultado = await criarTransacao(
      descricao,
      Number(valor),
      tipo,
      Number(pessoaId)
    );

    if (!resultado.ok) {
      setErro(resultado.erro ?? "Erro ao criar transação.");
      return;
    }

    setDescricao("");
    setValor("");
    setPessoaId("");
    await carregarDados();
  }

  function nomeDaPessoa(id: number): string {
    return pessoas.find((p) => p.id === id)?.nome ?? "Desconhecido";
  }

  return (
    <section>
      <h2>Cadastro de Transações</h2>

      <form onSubmit={handleSubmit}>
        <input
          type="text"
          placeholder="Descrição"
          value={descricao}
          onChange={(e) => setDescricao(e.target.value)}
        />
        <input
          type="number"
          placeholder="Valor"
          value={valor}
          onChange={(e) => setValor(e.target.value)}
        />
        <select value={tipo} onChange={(e) => setTipo(Number(e.target.value) as 0 | 1)}>
          <option value={0}>Despesa</option>
          <option value={1}>Receita</option>
        </select>
        <select value={pessoaId} onChange={(e) => setPessoaId(e.target.value)}>
          <option value="">Selecione a pessoa</option>
          {pessoas.map((p) => (
            <option key={p.id} value={p.id}>
              {p.nome}
            </option>
          ))}
        </select>
        <button type="submit">Cadastrar</button>
      </form>

      {erro && <p style={{ color: "red" }}>{erro}</p>}

      <ul>
        {transacoes.map((t) => (
          <li key={t.id}>
            {t.descricao} — R$ {t.valor.toFixed(2)} —{" "}
            {t.tipo === 0 ? "Despesa" : "Receita"} — {nomeDaPessoa(t.pessoaId)}
          </li>
        ))}
      </ul>
    </section>
  );
}