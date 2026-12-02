import type { Metadata } from 'next';
import { Clientes } from '@/components/clientes/Clientes';

export const metadata: Metadata = { title: 'Clientes · Motor de Orçamento' };

export default function PaginaClientes() {
  return <Clientes />;
}
