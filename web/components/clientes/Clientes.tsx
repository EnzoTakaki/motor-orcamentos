'use client';
import { AnimatePresence, motion } from 'framer-motion';
import { useRouter } from 'next/navigation';
import { useCallback, useEffect, useMemo, useState } from 'react';
import { api, ErroApi, porteDaApi, propostaDaApi, type ClienteApi, type ClienteDetalheApi } from '@/lib/api';
import { historicoStore } from '@/lib/historico';
import { formatarData, formatarMoeda } from '@/lib/formatar';
import { PORTES } from '@/lib/orcamento';
import { useToast } from '@/components/providers/ToastProvider';
import { containerStagger, itemStagger } from '@/components/motion/Stagger';
import { Entrada as Input } from '@/components/ui/Campo';
import { MotionButton } from '@/components/ui/MotionButton';
import { Modal } from '@/components/ui/Modal';
import { ClienteForm, type DadosCliente } from './ClienteForm';

const formatarDocumento = (d: string | null) => {
  if (!d) return 'sem CPF/CNPJ';
  if (d.length === 11) return d.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, '$1.$2.$3-$4');
  if (d.length === 14) return d.replace(/(\d{2})(\d{3})(\d{3})(\d{4})(\d{2})/, '$1.$2.$3/$4-$5');
  return d;
};

export function Clientes() {
  const [clientes, setClientes] = useState<ClienteApi[] | null>(null);
  const [erro, setErro] = useState<string | null>(null);
  const [busca, setBusca] = useState('');
  const [formAberto, setFormAberto] = useState(false);
  const [editando, setEditando] = useState<ClienteApi | null>(null);
  const [excluindo, setExcluindo] = useState<ClienteApi | null>(null);
  const [detalhe, setDetalhe] = useState<ClienteDetalheApi | null>(null);
  const toast = useToast();
  const router = useRouter();

  const carregar = useCallback(async () => {
    setErro(null);
    try { setClientes(await api.clientes.listar()); }
    catch (e) { setErro(e instanceof ErroApi ? e.message : 'Erro ao carregar os clientes.'); }
  }, []);

  useEffect(() => { void carregar(); }, [carregar]);

  const filtrados = useMemo(() => {
    const termo = busca.trim().toLowerCase();
    return (clientes ?? []).filter(c => !termo || c.nome.toLowerCase().includes(termo) || (c.documento ?? '').includes(termo.replace(/\D/g, '') || '§'));
  }, [clientes, busca]);

  const salvar = async (dados: DadosCliente) => {
    const corpo = { nome: dados.nome, documento: dados.documento, email: dados.email, porte: dados.porte };
    if (editando) {
      await api.clientes.atualizar(editando.id, corpo);
      toast('Cliente atualizado.');
    } else {
      await api.clientes.criar(corpo);
      toast('Cliente cadastrado.');
    }
    await carregar();
  };

  const confirmarExclusao = async () => {
    if (!excluindo) return;
    try {
      await api.clientes.remover(excluindo.id);
      historicoStore.removerDoCliente(excluindo.id);
      toast(`${excluindo.nome} e ${excluindo.quantidadeOrcamentos} orçamento(s) foram excluídos.`, 'info');
      setExcluindo(null);
      await carregar();
    } catch (e) {
      toast(e instanceof ErroApi ? e.message : 'Não foi possível excluir.', 'error');
    }
  };

  const abrirDetalhe = async (c: ClienteApi) => {
    try { setDetalhe(await api.clientes.obter(c.id)); }
    catch (e) { toast(e instanceof ErroApi ? e.message : 'Não foi possível abrir o cliente.', 'error'); }
  };

  const totalGeral = (clientes ?? []).reduce((s, c) => s + c.valorTotalOrcado, 0);

  return (
    <div className="flex flex-col gap-5">
      <motion.header initial={{ opacity: 0, y: 10 }} animate={{ opacity: 1, y: 0 }} className="flex flex-wrap items-end justify-between gap-4">
        <div>
          <span className="text-[11px] font-bold uppercase tracking-[0.14em] text-accent">Cadastro</span>
          <h1 className="text-2xl font-bold tracking-tight sm:text-3xl">Clientes</h1>
          <p className="text-xs text-muted">
            {clientes ? `${clientes.length} cliente(s) · ${formatarMoeda(totalGeral)} em orçamentos` : 'Carregando clientes do banco…'}
          </p>
        </div>
        <MotionButton onClick={() => { setEditando(null); setFormAberto(true); }}>＋ Novo cliente</MotionButton>
      </motion.header>

      <div className="max-w-md">
        <label htmlFor="busca-clientes" className="sr-only">Buscar cliente</label>
        <Input id="busca-clientes" value={busca} onChange={e => setBusca(e.target.value)} placeholder="Buscar por nome ou CPF/CNPJ…" />
      </div>

      {erro && (
        <div className="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-danger/35 bg-danger/10 px-4 py-3 text-sm">
          <span><strong>API fora do ar.</strong> {erro}</span>
          <MotionButton tamanho="sm" variante="secondary" onClick={carregar}>Tentar de novo</MotionButton>
        </div>
      )}

      {!clientes && !erro && (
        <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
          {[0, 1, 2].map(i => (
            <motion.div key={i} className="h-40 rounded-xl bg-surface" animate={{ opacity: [0.5, 1, 0.5] }} transition={{ duration: 1.2, repeat: Infinity, delay: i * 0.15 }} />
          ))}
        </div>
      )}

      {clientes && filtrados.length === 0 && (
        <p className="rounded-xl border border-dashed border-line px-4 py-10 text-center text-sm text-muted">
          {clientes.length === 0 ? 'Nenhum cliente cadastrado. Clique em "Novo cliente" ou salve um orçamento na calculadora.' : 'Nenhum cliente encontrado para essa busca.'}
        </p>
      )}

      {clientes && filtrados.length > 0 && (
        <motion.ul key={busca} variants={containerStagger(0.05)} initial="oculto" animate="visivel" className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
          <AnimatePresence>
            {filtrados.map(c => (
              <motion.li
                key={c.id}
                layout
                variants={itemStagger}
                exit={{ opacity: 0, scale: 0.95 }}
                whileHover={{ y: -3 }}
                className="flex flex-col gap-3 rounded-xl border border-line bg-surface p-4 transition-shadow hover:shadow-lg hover:shadow-black/10"
              >
                <div className="flex items-start justify-between gap-2">
                  <div className="min-w-0">
                    <h2 className="truncate font-semibold">{c.nome}</h2>
                    <p className="truncate text-xs text-muted">{formatarDocumento(c.documento)} · {c.email ?? 'sem e-mail'}</p>
                  </div>
                  <span className="shrink-0 rounded-full border border-line px-2 py-0.5 text-[10px] text-muted">{PORTES[porteDaApi(c.porte)].rotulo}</span>
                </div>
                <div className="grid grid-cols-2 gap-2">
                  <div className="rounded-lg bg-field px-3 py-2">
                    <span className="block text-[10px] text-muted">Orçamentos</span>
                    <strong className="font-mono text-sm">{c.quantidadeOrcamentos}</strong>
                  </div>
                  <div className="min-w-0 rounded-lg bg-field px-3 py-2">
                    <span className="block text-[10px] text-muted">Total orçado</span>
                    <strong className="block truncate font-mono text-sm text-success">{formatarMoeda(c.valorTotalOrcado)}</strong>
                  </div>
                </div>
                <div className="flex flex-wrap gap-1.5">
                  <MotionButton tamanho="sm" variante="secondary" onClick={() => abrirDetalhe(c)}>Ver orçamentos</MotionButton>
                  <MotionButton tamanho="sm" variante="ghost" onClick={() => { setEditando(c); setFormAberto(true); }}>Editar</MotionButton>
                  <MotionButton tamanho="sm" variante="ghost" className="text-danger" onClick={() => setExcluindo(c)}>Excluir</MotionButton>
                </div>
              </motion.li>
            ))}
          </AnimatePresence>
        </motion.ul>
      )}

      <ClienteForm
        aberto={formAberto}
        onFechar={() => setFormAberto(false)}
        inicial={editando ? { nome: editando.nome, documento: editando.documento ?? '', email: editando.email ?? '', porte: porteDaApi(editando.porte) } : undefined}
        onSalvar={salvar}
      />

      <Modal
        aberto={!!excluindo}
        onFechar={() => setExcluindo(null)}
        titulo={`Excluir ${excluindo?.nome ?? ''}?`}
        descricao={`O cliente e os ${excluindo?.quantidadeOrcamentos ?? 0} orçamento(s) dele serão apagados do banco de dados.`}
        largura="sm"
        rodape={
          <>
            <MotionButton variante="secondary" onClick={() => setExcluindo(null)}>Cancelar</MotionButton>
            <MotionButton variante="danger" onClick={confirmarExclusao}>Excluir definitivamente</MotionButton>
          </>
        }
      >
        <p className="text-sm text-muted">Essa ação não pode ser desfeita.</p>
      </Modal>

      <Modal
        aberto={!!detalhe}
        onFechar={() => setDetalhe(null)}
        titulo={detalhe?.nome ?? ''}
        descricao={detalhe ? `Cliente desde ${formatarData(detalhe.dataCadastro)} · ${detalhe.orcamentos.length} orçamento(s)` : undefined}
        largura="md"
      >
        {detalhe && detalhe.orcamentos.length === 0 && <p className="text-sm text-muted">Este cliente ainda não tem orçamentos.</p>}
        {detalhe && detalhe.orcamentos.length > 0 && (
          <motion.ul variants={containerStagger(0.05, 0.1)} initial="oculto" animate="visivel" className="flex flex-col gap-2">
            {detalhe.orcamentos.map(propostaDaApi).map(p => (
              <motion.li key={p.id} variants={itemStagger} className="flex items-center justify-between gap-3 rounded-lg border border-line bg-field px-3 py-2">
                <div className="min-w-0">
                  <strong className="block truncate text-sm">#{p.id} · {p.entrada.projeto}</strong>
                  <span className="text-[11px] text-muted">{formatarData(p.dataCriacao)} · {p.modulosNomes.length} módulo(s) · {p.prazoSemanas} sem</span>
                </div>
                <div className="flex shrink-0 items-center gap-2">
                  <strong className="font-mono text-sm text-success">{formatarMoeda(p.precoFinal, p.entrada.moeda)}</strong>
                  <MotionButton tamanho="sm" variante="ghost" className="!h-7 text-accent" onClick={() => router.push(`/?carregar=${p.id}`)}>Abrir</MotionButton>
                </div>
              </motion.li>
            ))}
          </motion.ul>
        )}
      </Modal>
    </div>
  );
}
