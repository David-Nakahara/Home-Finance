import { useState, useEffect } from "react";
import type { TotaisPessoa } from "../Types";
import { listarTotais } from "../api";

export function ConsultaTotais() {
  const [totais, setTotais] = useState<TotaisPessoa[]>([]);

  async function carregarTotais() {
    const dados = await listarTotais();
    setTotais(dados);
  }

  useEffect(() => {
    carregarTotais();
  }, []);

  return (
    <section>
      <h2>Consulta de Totais</h2>
      <button onClick={carregarTotais}>Atualizar</button>

      <table>
        <thead>
          <tr>
            <th>Pessoa</th>
            <th>Total Receitas</th>
            <th>Total Despesas</th>
            <th>Saldo</th>
          </tr>
        </thead>
        <tbody>
          {totais.map((t) => {
            const ehTotalGeral = t.pessoaId === null;
            return (
              <tr
                key={t.pessoaId ?? "total-geral"}
                className={ehTotalGeral ? "linha-total-geral" : undefined}
                style={ehTotalGeral ? { fontWeight: "bold" } : undefined}
              >
                <td>{ehTotalGeral ? "Total Geral" : t.nome}</td>
                <td>R$ {t.totalReceitas.toFixed(2)}</td>
                <td>R$ {t.totalDespesas.toFixed(2)}</td>
                <td className={t.saldo >= 0 ? "saldo-positivo" : "saldo-negativo"}>
                  R$ {t.saldo.toFixed(2)}
                </td>
              </tr>
            );
          })}
        </tbody>
      </table>
    </section>
  );
}