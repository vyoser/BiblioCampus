import { Component, input } from '@angular/core';

/** Mostra a lista de erros devolvida pela API (ex.: mensagens 400 da biblioteca de validação). */
@Component({
  selector: 'app-caixa-erros',
  template: `
    @if (erros().length) {
      <div class="alerta-erro" role="alert">
        <strong>Não foi possível concluir:</strong>
        <ul>
          @for (erro of erros(); track $index) {
            <li>{{ erro }}</li>
          }
        </ul>
      </div>
    }
  `,
})
export class CaixaErros {
  readonly erros = input<string[]>([]);
}
