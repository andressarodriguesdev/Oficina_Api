/**
 * Períodos usados no Dashboard e na lista de OS. Ficam num lugar só para que
 * os números dos cards e a lista aberta por eles contem exatamente igual.
 */
export type Periodo = 'todos' | 'hoje' | '7dias' | '30dias';

export const PERIODOS: { valor: Periodo; label: string }[] = [
  { valor: 'todos', label: 'Todo o período' },
  { valor: 'hoje', label: 'Hoje' },
  { valor: '7dias', label: 'Últimos 7 dias' },
  { valor: '30dias', label: 'Últimos 30 dias' },
];

export function ehPeriodo(valor: string | null | undefined): valor is Periodo {
  return PERIODOS.some((p) => p.valor === valor);
}

export function periodoLabel(periodo: Periodo): string {
  return PERIODOS.find((p) => p.valor === periodo)?.label ?? 'Todo o período';
}

function semHora(data: Date): Date {
  return new Date(data.getFullYear(), data.getMonth(), data.getDate());
}

/** A data (ISO) cai no período? Compara só o dia, no fuso do navegador. */
export function dentroDoPeriodo(
  dataIso: string,
  periodo: Periodo,
  agora: Date = new Date(),
): boolean {
  if (periodo === 'todos') return true;

  const dia = semHora(new Date(dataIso));
  const hoje = semHora(agora);

  if (periodo === 'hoje') return dia.getTime() === hoje.getTime();

  const limite = new Date(hoje);
  limite.setDate(limite.getDate() - (periodo === '7dias' ? 7 : 30));

  return dia >= limite;
}
