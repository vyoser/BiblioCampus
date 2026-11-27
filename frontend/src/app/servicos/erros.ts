import { HttpErrorResponse } from '@angular/common/http';

/**
 * Converte o erro do HttpClient em uma lista de mensagens para mostrar na tela.
 * A API devolve { mensagem, erros: [...] } em 400/401/404 (vindas da biblioteca de validação).
 */
export function extrairErros(erro: unknown): string[] {
  if (erro instanceof HttpErrorResponse) {
    if (erro.status === 0) {
      return ['Não foi possível falar com a API. Ela está rodando em http://localhost:5080?'];
    }
    const corpo = erro.error as { mensagem?: string; erros?: string[] } | null;
    if (corpo?.erros?.length) return corpo.erros;
    if (corpo?.mensagem) return [corpo.mensagem];
    return [`Erro ${erro.status} ao chamar a API.`];
  }
  return ['Erro inesperado.'];
}

/** Datas da API chegam como "2026-11-27T00:00:00"; o <input type="date"> quer "2026-11-27". */
export function paraInputData(data: string | null | undefined): string | null {
  return data ? data.substring(0, 10) : null;
}
