'use client';
import { useEffect, useSyncExternalStore } from 'react';
import { historicoStore } from '@/lib/historico';

// Orçamentos salvos no banco. Busca na API na primeira vez que algum componente usa.
export function useHistorico() {
  const estado = useSyncExternalStore(historicoStore.subscribe, historicoStore.getSnapshot, historicoStore.getServerSnapshot);
  useEffect(() => { historicoStore.garantirCarregado(); }, []);
  return estado;
}
