'use client';
import { useEffect, useState } from 'react';
import { PORTES, type PorteChave } from '@/lib/orcamento';
import { Campo, Entrada as Input, Selecao } from '@/components/ui/Campo';
import { MotionButton } from '@/components/ui/MotionButton';
import { Modal } from '@/components/ui/Modal';

export interface DadosCliente { nome: string; documento: string; email: string; porte: PorteChave }
const VAZIO: DadosCliente = { nome: '', documento: '', email: '', porte: 'pequena' };

interface Props {
  aberto: boolean;
  onFechar: () => void;
  inicial?: DadosCliente;          // presente = edição
  onSalvar: (dados: DadosCliente) => Promise<void>;
}

// Modal de cadastro/edição de cliente
export function ClienteForm({ aberto, onFechar, inicial, onSalvar }: Props) {
  const [dados, setDados] = useState<DadosCliente>(VAZIO);
  const [salvando, setSalvando] = useState(false);
  const [erro, setErro] = useState<string | null>(null);

  useEffect(() => { if (aberto) { setDados(inicial ?? VAZIO); setErro(null); } }, [aberto, inicial]);

  const enviar = async (e?: React.FormEvent) => {
    e?.preventDefault();
    if (!dados.nome.trim()) return setErro('Informe o nome do cliente.');
    setSalvando(true);
    setErro(null);
    try { await onSalvar(dados); onFechar(); }
    catch (err) { setErro(err instanceof Error ? err.message : 'Não foi possível salvar.'); }
    finally { setSalvando(false); }
  };

  return (
    <Modal
      aberto={aberto}
      onFechar={onFechar}
      titulo={inicial ? 'Editar cliente' : 'Novo cliente'}
      descricao={inicial ? 'Altere os dados e salve.' : 'O cliente fica gravado no banco e aparece na calculadora.'}
      largura="sm"
      rodape={
        <>
          <MotionButton variante="secondary" onClick={onFechar}>Cancelar</MotionButton>
          <MotionButton onClick={() => enviar()} disabled={salvando}>{salvando ? 'Salvando…' : 'Salvar'}</MotionButton>
        </>
      }
    >
      <form onSubmit={enviar} className="flex flex-col gap-4">
        <Campo rotulo="Nome / razão social *">{id => <Input id={id} value={dados.nome} onChange={e => setDados({ ...dados, nome: e.target.value })} placeholder="Ex.: Acme Corp" autoFocus />}</Campo>
        <Campo rotulo="CPF ou CNPJ">{id => <Input id={id} value={dados.documento} onChange={e => setDados({ ...dados, documento: e.target.value })} placeholder="Somente números ou com pontuação" inputMode="numeric" />}</Campo>
        <Campo rotulo="E-mail">{id => <Input id={id} type="email" value={dados.email} onChange={e => setDados({ ...dados, email: e.target.value })} placeholder="contato@empresa.com" />}</Campo>
        <Campo rotulo="Porte da empresa">{id => <Selecao<PorteChave> id={id} valor={dados.porte} onMudar={porte => setDados({ ...dados, porte })}
          opcoes={(Object.keys(PORTES) as PorteChave[]).map(k => ({ valor: k, rotulo: PORTES[k].rotulo }))} />}</Campo>
        {erro && <p role="alert" className="rounded-lg border border-danger/30 bg-danger/10 px-3 py-2 text-sm text-danger">{erro}</p>}
        <button type="submit" hidden />
      </form>
    </Modal>
  );
}
