// Store dos orçamentos salvos no banco (via API), compatível com useSyncExternalStore.
import { api, ErroApi } from './api';
import type { Proposta } from './orcamento';

export type EstadoOrcamentos =
  | { status: 'ocioso' | 'carregando'; lista: Proposta[]; erro?: undefined }
  | { status: 'ok'; lista: Proposta[]; erro?: undefined }
  | { status: 'erro'; lista: Proposta[]; erro: string };

const INICIAL: EstadoOrcamentos = { status: 'ocioso', lista: [] };
let estado: EstadoOrcamentos = INICIAL;
let carregamento: Promise<void> | null = null;
const ocultos = new Set<string>();           // excluídos aguardando o "Desfazer"
const ouvintes = new Set<() => void>();

function definir(novo: EstadoOrcamentos) {
  estado = novo;
  ouvintes.forEach(fn => fn());
}

const visiveis = (lista: Proposta[]) => lista.filter(p => !ocultos.has(p.id));

export const historicoStore = {
  subscribe(fn: () => void) { ouvintes.add(fn); return () => { ouvintes.delete(fn); }; },
  getSnapshot: () => estado,
  getServerSnapshot: () => INICIAL,

  carregar(): Promise<void> {
    if (carregamento) return carregamento;
    definir({ status: 'carregando', lista: estado.lista });
    carregamento = api.orcamentos.listar()
      .then(lista => definir({ status: 'ok', lista: visiveis(lista) }))
      .catch((e: unknown) => definir({ status: 'erro', lista: estado.lista, erro: e instanceof ErroApi ? e.message : 'Erro ao carregar os orçamentos.' }))
      .finally(() => { carregamento = null; });
    return carregamento;
  },

  garantirCarregado() { if (estado.status === 'ocioso') void historicoStore.carregar(); },

  // Chamado depois que a API salvou o orçamento
  adicionar(p: Proposta) { definir({ status: 'ok', lista: [p, ...estado.lista.filter(x => x.id !== p.id)] }); },

  /**
   * Some com o item na hora e só envia o DELETE depois de alguns segundos.
   * Retorna a função "desfazer". Se a API recusar, o item volta para a lista.
   */
  removerComDesfazer(id: string, aoFalhar: (msg: string) => void, atraso = 5000) {
    const item = estado.lista.find(p => p.id === id);
    if (!item) return () => {};
    ocultos.add(id);
    definir({ ...estado, lista: estado.lista.filter(p => p.id !== id) } as EstadoOrcamentos);

    const restaurar = () => {
      ocultos.delete(id);
      const lista = [...estado.lista, item].sort((a, b) => b.dataCriacao.localeCompare(a.dataCriacao));
      definir({ ...estado, lista } as EstadoOrcamentos);
    };
    const timer = setTimeout(() => {
      api.orcamentos.remover(id)
        .then(() => ocultos.delete(id))
        .catch((e: unknown) => { restaurar(); aoFalhar(e instanceof ErroApi ? e.message : 'Não foi possível excluir o orçamento.'); });
    }, atraso);

    return () => { clearTimeout(timer); restaurar(); };
  },

  // Remove da lista local os orçamentos de um cliente excluído (a API já apagou em cascata)
  removerDoCliente(clienteId: number) {
    definir({ ...estado, lista: estado.lista.filter(p => p.clienteId !== clienteId) } as EstadoOrcamentos);
  },
};
