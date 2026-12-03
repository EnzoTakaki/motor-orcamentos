// Cliente HTTP da API C# (MotorOrcamento.Api).
// Converte entre o formato da API (enums "Pequena", "Pleno"...) e o formato usado no site.
import type { Criticidade, Entrada, Moeda, Nivel, PorteChave, Proposta } from './orcamento';

export const API_URL = (process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5080').replace(/\/$/, '');

export class ErroApi extends Error {
  constructor(mensagem: string, public status: number) { super(mensagem); }
}

async function requisitar<T>(caminho: string, init?: RequestInit): Promise<T> {
  let resposta: Response;
  try {
    resposta = await fetch(`${API_URL}${caminho}`, {
      ...init,
      headers: { 'Content-Type': 'application/json', ...init?.headers },
    });
  } catch {
    // Site publicado (ex.: Vercel) tentando falar com "localhost": falta configurar a variável
    const apiLocal = /localhost|127\.0\.0\.1/.test(API_URL);
    const siteLocal = typeof window !== 'undefined' && /localhost|127\.0\.0\.1/.test(window.location.hostname);
    if (apiLocal && !siteLocal) {
      throw new ErroApi('O endereço da API não foi configurado. Defina a variável NEXT_PUBLIC_API_URL na Vercel e faça um novo deploy.', 0);
    }
    throw new ErroApi(
      siteLocal
        ? 'Não foi possível conectar à API. Verifique se ela está rodando (dotnet run na pasta api).'
        : 'Não foi possível conectar à API. Se ela está num servidor gratuito, pode levar até 1 minuto para "acordar": tente de novo.',
      0,
    );
  }
  if (resposta.status === 204) return undefined as T;
  const corpo = await resposta.json().catch(() => null);
  if (!resposta.ok) {
    // ProblemDetails: "detail" (regra de negócio) ou "errors" (validação de campos)
    const erros = corpo?.errors ? Object.values(corpo.errors as Record<string, string[]>).flat().join(' ') : null;
    throw new ErroApi(corpo?.detail || erros || corpo?.title || `Erro ${resposta.status}`, resposta.status);
  }
  return corpo as T;
}

// ---------- Tipos da API ----------
type PorteApi = 'Pequena' | 'Media' | 'Grande';
type NivelApi = 'Junior' | 'Pleno' | 'Senior';
type CriticidadeApi = 'Nenhum' | 'Baixo' | 'Medio' | 'Alto' | 'Urgente';

export interface ClienteApi {
  id: number; nome: string; documento: string | null; email: string | null; porte: PorteApi; dataCadastro: string;
  quantidadeOrcamentos: number; valorTotalOrcado: number; ultimoOrcamento: string | null;
}
export interface ClienteDetalheApi {
  id: number; nome: string; documento: string | null; email: string | null; porte: PorteApi; dataCadastro: string;
  orcamentos: OrcamentoApi[];
}
interface OrcamentoApi {
  id: number; dataCriacao: string; clienteId: number; clienteNome: string; projeto: string;
  porte: PorteApi; moeda: Moeda; nivel: NivelApi; valorHora: number; fatorIA: number;
  complexidadeFront: number; complexidadeBack: number; margemLucro: number; aliquota: number;
  criticidade: CriticidadeApi; horasSLA: number; cloudBase: number;
  modulos: { codigo: string; nome: string; horas: number; pontosFuncao: number; usaIA: boolean }[];
  totalPF: number; pfHumano: number; pfIA: number; horasBrutas: number; horasPoupadasIA: number; horasFinais: number;
  custoTecnico: number; custoComplexidade: number; custoAjustadoPorte: number; valorLucro: number;
  valorImposto: number; precoFinal: number; prazoSemanas: number; valorSLA: number; tokensMes: number; recorrenteCloud: number;
}

// ---------- Conversões de enums ----------
const capitalizar = (s: string) => s.charAt(0).toUpperCase() + s.slice(1).toLowerCase();
export const porteParaApi = (p: PorteChave) => capitalizar(p) as PorteApi;
export const porteDaApi = (p: PorteApi) => p.toLowerCase() as PorteChave;
const nivelParaApi = (n: Nivel) => capitalizar(n || 'Pleno') as NivelApi;
const nivelDaApi = (n: NivelApi) => n.toUpperCase() as Nivel;
const criticidadeParaApi = (c: Criticidade) => capitalizar(c) as CriticidadeApi;
const criticidadeDaApi = (c: CriticidadeApi) => c.toLowerCase() as Criticidade;

export function propostaDaApi(o: OrcamentoApi): Proposta {
  const entrada: Entrada = {
    projeto: o.projeto, cliente: o.clienteNome, porte: porteDaApi(o.porte), moeda: o.moeda,
    modulos: o.modulos.map(m => m.codigo), nivel: nivelDaApi(o.nivel), valorHora: o.valorHora,
    fatorIA: o.fatorIA, compFront: o.complexidadeFront, compBack: o.complexidadeBack, margemLucro: o.margemLucro,
    aliquota: o.aliquota, criticidade: criticidadeDaApi(o.criticidade), horasSLA: o.horasSLA, cloudBase: o.cloudBase,
  };
  return {
    id: String(o.id), clienteId: o.clienteId, dataCriacao: o.dataCriacao, entrada,
    modulosNomes: o.modulos.map(m => m.nome), totalPF: o.totalPF, pfHumano: o.pfHumano, pfIA: o.pfIA,
    horasBrutas: o.horasBrutas, horasPoupadasIA: o.horasPoupadasIA, horasFinais: o.horasFinais,
    custoTecnico: o.custoTecnico, custoComplexidade: o.custoComplexidade, custoAjustadoPorte: o.custoAjustadoPorte,
    valorLucro: o.valorLucro, valorImposto: o.valorImposto, precoFinal: o.precoFinal,
    prazoSemanas: o.prazoSemanas, valorSLA: o.valorSLA, recorrenteCloud: o.recorrenteCloud,
  };
}

function entradaParaApi(e: Entrada, clienteId?: number) {
  return {
    clienteId: clienteId ?? null,
    clienteNome: e.cliente.trim(),
    projeto: e.projeto.trim(), porte: porteParaApi(e.porte), moeda: e.moeda, nivel: nivelParaApi(e.nivel),
    valorHora: e.valorHora, fatorIA: e.fatorIA, complexidadeFront: e.compFront, complexidadeBack: e.compBack,
    margemLucro: e.margemLucro, aliquota: e.aliquota, criticidade: criticidadeParaApi(e.criticidade),
    horasSLA: e.horasSLA, cloudBase: e.cloudBase, modulos: e.modulos,
  };
}

// ---------- Endpoints ----------
export const api = {
  orcamentos: {
    listar: async (clienteId?: number) =>
      (await requisitar<OrcamentoApi[]>(`/api/orcamentos${clienteId ? `?clienteId=${clienteId}` : ''}`)).map(propostaDaApi),
    obter: async (id: string) => propostaDaApi(await requisitar<OrcamentoApi>(`/api/orcamentos/${encodeURIComponent(id)}`)),
    criar: async (entrada: Entrada, clienteId?: number) =>
      propostaDaApi(await requisitar<OrcamentoApi>('/api/orcamentos', { method: 'POST', body: JSON.stringify(entradaParaApi(entrada, clienteId)) })),
    remover: (id: string) => requisitar<void>(`/api/orcamentos/${encodeURIComponent(id)}`, { method: 'DELETE' }),
  },
  clientes: {
    listar: (busca?: string) => requisitar<ClienteApi[]>(`/api/clientes${busca ? `?busca=${encodeURIComponent(busca)}` : ''}`),
    obter: (id: number) => requisitar<ClienteDetalheApi>(`/api/clientes/${id}`),
    criar: (dados: { nome: string; documento?: string; email?: string; porte: PorteChave }) =>
      requisitar<ClienteDetalheApi>('/api/clientes', { method: 'POST', body: JSON.stringify({ ...dados, porte: porteParaApi(dados.porte) }) }),
    atualizar: (id: number, dados: { nome?: string; documento?: string; email?: string; porte?: PorteChave }) =>
      requisitar<ClienteDetalheApi>(`/api/clientes/${id}`, {
        method: 'PATCH', body: JSON.stringify({ ...dados, porte: dados.porte ? porteParaApi(dados.porte) : undefined }),
      }),
    remover: (id: number) => requisitar<void>(`/api/clientes/${id}`, { method: 'DELETE' }),
  },
};
