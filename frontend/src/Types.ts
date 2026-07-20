

export type TipoTransacao = 0 | 1;

export interface Pessoa {
  id: number;
  nome: string;
  idade: number;
}

export interface Transacao {
  id: number;
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  pessoaId: number;
}

export interface TotaisPessoa {
  pessoaId: number | null;
  nome: string | null;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}