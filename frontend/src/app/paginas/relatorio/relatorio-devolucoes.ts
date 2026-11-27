import { CurrencyPipe, DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CaixaErros } from '../../componentes/caixa-erros';
import { RelatorioDevolucoes } from '../../modelos/modelos';
import { extrairErros } from '../../servicos/erros';
import { RelatorioService } from '../../servicos/relatorio.service';

/** Relatório de devoluções calculado pela API. */
@Component({
  selector: 'app-relatorio-devolucoes',
  imports: [FormsModule, DecimalPipe, CurrencyPipe, CaixaErros],
  template: `
    <h2>Relatório de devoluções</h2>
    <p class="subtitulo">
      Taxa no prazo = livros devolvidos até a data combinada ÷ livros devolvidos. A multa é de
      {{ (relatorio()?.multaPorDia ?? 1) | currency: 'BRL' }} por dia de atraso. O período filtra pela data do empréstimo.
    </p>

    <form class="filtros" (ngSubmit)="carregar()">
      <label>De <input type="date" name="inicio" [(ngModel)]="inicio" /></label>
      <label>Até <input type="date" name="fim" [(ngModel)]="fim" /></label>
      <button class="botao primario" type="submit">Calcular</button>
      <button class="botao" type="button" (click)="limpar()">Todo o período</button>
    </form>

    <app-caixa-erros [erros]="erros()" />

    @if (relatorio(); as r) {
      <div class="indicadores">
        <div class="indicador destaque" [class.ruim]="r.taxaNoPrazoPercentual < 80">
          <span>Devolvidos no prazo</span>
          <strong>{{ r.taxaNoPrazoPercentual | number: '1.1-1' }}%</strong>
        </div>
        <div class="indicador"><span>Empréstimos</span><strong>{{ r.totalEmprestimos }}</strong></div>
        <div class="indicador"><span>Devolvidos</span><strong>{{ r.devolvidos }}</strong></div>
        <div class="indicador"><span>Com atraso</span><strong>{{ r.devolvidosComAtraso }}</strong></div>
        <div class="indicador"><span>Em aberto</span><strong>{{ r.emAberto }}</strong></div>
        <div class="indicador"><span>Em aberto atrasados</span><strong>{{ r.emAbertoAtrasados }}</strong></div>
        <div class="indicador"><span>Multas</span><strong>{{ r.multaTotal | currency: 'BRL' }}</strong></div>
      </div>

      <div class="duas-colunas">
        <div>
          <h3>Livros mais emprestados</h3>
          <table class="tabela">
            <thead><tr><th>Livro</th><th>Empréstimos</th><th></th></tr></thead>
            <tbody>
              @for (l of r.livrosMaisEmprestados; track l.livroId) {
                <tr>
                  <td>{{ l.titulo }}<br /><small class="subtitulo">{{ l.autor }}</small></td>
                  <td>{{ l.totalEmprestimos }}</td>
                  <td class="barra-celula">
                    <div class="barra" [style.width.%]="(l.totalEmprestimos / maiorTotal()) * 100"></div>
                  </td>
                </tr>
              } @empty {
                <tr><td colspan="3">Nenhum empréstimo no período.</td></tr>
              }
            </tbody>
          </table>
        </div>

        <div>
          <h3>Atrasos e multas por aluno</h3>
          <table class="tabela">
            <thead><tr><th>Aluno</th><th>Empréstimos</th><th>Atrasos</th><th>Multa</th></tr></thead>
            <tbody>
              @for (a of r.porAluno; track a.alunoId) {
                <tr>
                  <td>{{ a.nome }}<br /><small class="subtitulo">RA {{ a.ra }}</small></td>
                  <td>{{ a.totalEmprestimos }}</td>
                  <td>{{ a.atrasos }}</td>
                  <td>{{ a.multa | currency: 'BRL' }}</td>
                </tr>
              } @empty {
                <tr><td colspan="4">Nenhum empréstimo no período.</td></tr>
              }
            </tbody>
          </table>
        </div>
      </div>
    }
  `,
})
export class RelatorioDevolucoesPagina implements OnInit {
  private service = inject(RelatorioService);

  inicio: string | null = null;
  fim: string | null = null;
  relatorio = signal<RelatorioDevolucoes | null>(null);
  erros = signal<string[]>([]);

  ngOnInit(): void {
    this.carregar();
  }

  /** Maior quantidade do ranking, para desenhar as barras proporcionais. */
  maiorTotal(): number {
    const lista = this.relatorio()?.livrosMaisEmprestados ?? [];
    return Math.max(1, ...lista.map((l) => l.totalEmprestimos));
  }

  carregar(): void {
    this.erros.set([]);
    this.service.devolucoes(this.inicio, this.fim).subscribe({
      next: (r) => this.relatorio.set(r),
      error: (erro) => this.erros.set(extrairErros(erro)), // ex.: data inicial maior que a final
    });
  }

  limpar(): void {
    this.inicio = null;
    this.fim = null;
    this.carregar();
  }
}
