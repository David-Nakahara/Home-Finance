import { useState, useEffect } from "react";
import type { Pessoa } from "../Types";
import { listarPessoas, criarPessoa, removerPessoa } from "../api";

export function CadastroPessoa() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [nome, setNome] = useState("");
  const [idade, setIdade] = useState("");

  async function carregarPessoas() {
    const dados = await listarPessoas();
    setPessoas(dados);
  }

  useEffect(() => {
    carregarPessoas();
  }, []);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();

    if (!nome.trim() || idade === "") return;

    await criarPessoa(nome, Number(idade));
    setNome("");
    setIdade("");
    await carregarPessoas();
  }

  async function handleRemover(id: number) {
    await removerPessoa(id);
    await carregarPessoas();
  }

  return (
    <section>
      <h2>Cadastro de Pessoas</h2>

      <form onSubmit={handleSubmit}>
        <input
          type="text"
          placeholder="Nome"
          value={nome}
          onChange={(e) => setNome(e.target.value)}
        />
        <input
          type="number"
          placeholder="Idade"
          value={idade}
          onChange={(e) => setIdade(e.target.value)}
        />
        <button type="submit">Cadastrar</button>
      </form>

      <ul>
        {pessoas.map((pessoa) => (
          <li key={pessoa.id}>
            {pessoa.nome} ({pessoa.idade} anos)
            <button onClick={() => handleRemover(pessoa.id)}>Remover</button>
          </li>
        ))}
      </ul>
    </section>
  );
}