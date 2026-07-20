import type { Pessoa, Transacao, TotaisPessoa } from "./Types";


const API_URL = "http://localhost:5121/api";

// --- Pessoas ---

export async function listarPessoas(): Promise<Pessoa[]> {
  const resposta = await fetch(`${API_URL}/pessoas`);
  return resposta.json();
}

export async function criarPessoa(nome: string, idade: number): Promise<Pessoa> {
  const resposta = await fetch(`${API_URL}/pessoas`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ nome, idade }),
  });
  return resposta.json();
}

export async function removerPessoa(id: number): Promise<void> {
  await fetch(`${API_URL}/pessoas/${id}`, { method: "DELETE" });
}

// --- Transações ---

export async function listarTransacoes(): Promise<Transacao[]> {
  const resposta = await fetch(`${API_URL}/transacoes`);
  return resposta.json();
}

export async function criarTransacao(
  descricao: string,
  valor: number,
  tipo: number,
  pessoaId: number
): Promise<{ ok: boolean; erro?: string; transacao?: Transacao }> {
  const resposta = await fetch(`${API_URL}/transacoes`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ descricao, valor, tipo, pessoaId }),
  });

  if (!resposta.ok) {
    const erroBody = await resposta.json();
    return { ok: false, erro: erroBody.mensagem };
  }

  const transacao = await resposta.json();
  return { ok: true, transacao };
}



export async function listarTotais(): Promise<TotaisPessoa[]> {
  const resposta = await fetch(`${API_URL}/totais`);
  return resposta.json();
}