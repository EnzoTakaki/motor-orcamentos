'use client';
import { AnimatePresence, motion, useMotionValue, useTransform, type PanInfo } from 'framer-motion';
import { useHistorico } from '@/hooks/useHistorico';
import { historicoStore } from '@/lib/historico';
import { formatarData, formatarMoeda } from '@/lib/formatar';
import type { Proposta } from '@/lib/orcamento';
import { useToast } from '@/components/providers/ToastProvider';
import { MotionButton } from '@/components/ui/MotionButton';

const LIMIAR_EXCLUIR = -110;

// Item com gesto: arraste para a esquerda para excluir (com feedback visual progressivo)
function ItemHistorico({ proposta, onAbrir, onExcluir }: { proposta: Proposta; onAbrir: () => void; onExcluir: () => void }) {
  const x = useMotionValue(0);
  const opacidadeFundo = useTransform(x, [0, LIMIAR_EXCLUIR], [0, 1]);
  const escalaIcone = useTransform(x, [-30, LIMIAR_EXCLUIR], [0.6, 1.15]);

  const aoSoltar = (_: unknown, info: PanInfo) => {
    if (info.offset.x < LIMIAR_EXCLUIR || info.velocity.x < -600) onExcluir();
  };

  return (
    <motion.li
      layout
      initial={{ opacity: 0, y: 10 }}
      animate={{ opacity: 1, y: 0 }}
      exit={{ opacity: 0, x: -260, height: 0, marginBottom: 0, transition: { duration: 0.25 } }}
      className="relative overflow-hidden rounded-lg"
    >
      <motion.div style={{ opacity: opacidadeFundo }} className="absolute inset-0 flex items-center justify-end rounded-lg bg-danger/90 pr-4 text-white" aria-hidden>
        <motion.span style={{ scale: escalaIcone }} className="text-sm font-semibold">🗑 Excluir</motion.span>
      </motion.div>
      <motion.div
        drag="x"
        style={{ x }}
        dragConstraints={{ left: 0, right: 0 }}
        dragElastic={{ left: 0.7, right: 0.05 }}
        onDragEnd={aoSoltar}
        whileDrag={{ scale: 1.02, cursor: 'grabbing' }}
        className="relative flex cursor-grab touch-pan-y items-center justify-between gap-2 rounded-lg border border-line bg-field px-3 py-2"
      >
        <div className="min-w-0">
          <strong className="block truncate text-[13px]">{proposta.entrada.cliente} — {proposta.entrada.projeto}</strong>
          <span className="text-[11px] text-muted">{formatarData(proposta.dataCriacao)} · {formatarMoeda(proposta.precoFinal, proposta.entrada.moeda)}</span>
        </div>
        <div className="flex shrink-0 gap-1">
          <MotionButton tamanho="sm" variante="ghost" className="!h-7 text-accent" onClick={onAbrir}>Abrir</MotionButton>
          <MotionButton tamanho="sm" variante="ghost" className="!h-7 !px-2 text-danger" onClick={onExcluir} aria-label={`Excluir ${proposta.entrada.cliente}`}>✕</MotionButton>
        </div>
      </motion.div>
    </motion.li>
  );
}

function Esqueleto() {
  return (
    <div className="flex flex-col gap-1.5" aria-label="Carregando orçamentos">
      {[0, 1, 2].map(i => (
        <motion.div key={i} className="h-[52px] rounded-lg bg-field"
          animate={{ opacity: [0.5, 1, 0.5] }} transition={{ duration: 1.2, repeat: Infinity, delay: i * 0.15 }} />
      ))}
    </div>
  );
}

export function Historico({ onAbrir }: { onAbrir: (p: Proposta) => void }) {
  const { status, lista, erro } = useHistorico();
  const toast = useToast();

  const excluir = (p: Proposta) => {
    const desfazer = historicoStore.removerComDesfazer(p.id, msg => toast(msg, 'error'));
    toast('Orçamento removido.', 'info', { rotulo: 'Desfazer', onClick: desfazer });
  };

  return (
    <section className="rounded-2xl border border-line bg-surface p-4" aria-label="Orçamentos salvos">
      <div className="mb-3 flex items-center justify-between">
        <h3 className="text-xs font-semibold uppercase tracking-wider text-muted">🗄 Salvos no banco ({lista.length})</h3>
        <MotionButton variante="ghost" tamanho="sm" className="!h-7" onClick={() => historicoStore.carregar()} disabled={status === 'carregando'}>
          <motion.span animate={status === 'carregando' ? { rotate: 360 } : { rotate: 0 }}
            transition={status === 'carregando' ? { repeat: Infinity, duration: 0.8, ease: 'linear' } : { duration: 0.2 }}
            className="inline-block">↻</motion.span>
          Atualizar
        </MotionButton>
      </div>

      {status === 'erro' ? (
        <div className="rounded-lg border border-danger/30 bg-danger/10 p-3 text-xs text-fg">
          <p>{erro}</p>
          <MotionButton tamanho="sm" variante="secondary" className="mt-2" onClick={() => historicoStore.carregar()}>Tentar de novo</MotionButton>
        </div>
      ) : (status === 'carregando' || status === 'ocioso') && lista.length === 0 ? (
        <Esqueleto />
      ) : lista.length === 0 ? (
        <p className="py-3 text-center text-xs text-muted">Nenhum orçamento salvo. Use 💾 Salvar para gravar no banco.</p>
      ) : (
        <>
          <ul className="scroll-fino flex max-h-64 flex-col gap-1.5 overflow-y-auto overflow-x-hidden">
            <AnimatePresence initial={false}>
              {lista.slice(0, 30).map(p => <ItemHistorico key={p.id} proposta={p} onAbrir={() => onAbrir(p)} onExcluir={() => excluir(p)} />)}
            </AnimatePresence>
          </ul>
          <p className="mt-2 text-center text-[11px] text-muted">Dica: arraste um item para a esquerda para excluir.</p>
        </>
      )}
    </section>
  );
}
