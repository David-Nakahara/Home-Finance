import { CadastroPessoa } from "./Components/CadastroPessoa";
import { CadastroTransacao } from "./Components/CadastroTransacao";
import { ConsultaTotais } from "./Components/ConsultaTotais";
import "./App.css";

function App() {
  return (
    <div className="app">
      <h1>Controle de Gastos Residenciais</h1>
      <CadastroPessoa />
      <hr />
      <CadastroTransacao />
      <hr />
      <ConsultaTotais />
    </div>
  );
}

export default App;