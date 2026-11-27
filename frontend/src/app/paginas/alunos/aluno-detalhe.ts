import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { CaixaErros } from '../../componentes/caixa-erros';
import { Aluno, Emprestimo } from '../../modelos/modelos';
import { AlunoService } from '../../servicos/aluno.service';
import { extrairErros } from '../../servicos/erros';

/** Tela do relacionamento 1:N — um aluno e todos os seus empréstimos. */
@Component({
  selector: 'app-aluno-detalhe',
  imports: [RouterLink, DatePipe, CurrencyPipe, CaixaErros],
  template: `
    <a routerLink="/alunos">&larr; Voltar</a>
    <app-caixa-erros [erros]="erros()" />

    @if (aluno(); as a) {
      <div class="cartao">
        <h2>{{ a.nome }}</h2>
        <p>
          RA {{ a.ra }} · CPF {{ a.cpf }} · Carteirinha válida até
          {{ a.validadeCarteirinha | date: 'dd/MM/yyyy' }} · {{ a.email ?? 'sem e-mail' }}
        </p>
      </div>

      <h3>Empréstimos deste aluno ({{ emprestimos().length }})</h3>
      <table class="tabela">
        <thead>
          <tr>
            <th>Livro</th>
            <th>Empréstimo</th>
            <th>Devolver até</th>
            <th>Devolvido em</th>
            <th>Status</th>
            <th>Multa</th>
          </tr>
        </thead>
        <tbody>
          @for (e of emprestimos(); track e.id) {
            <tr>
              <td>{{ e.livroTitulo }}</td>
              <td>{{ e.dataEmprestimo | date: 'dd/MM/yyyy' }}</td>
              <td>{{ e.dataPrevistaDevolucao | date: 'dd/MM/yyyy' }}</td>
              <td>{{ e.dataDevolucao ? (e.dataDevolucao | date: 'dd/MM/yyyy') : '—' }}</td>
              <td><span class="etiqueta" [attr.data-status]="e.status">{{ e.status }}</span></td>
              <td>{{ e.multa > 0 ? (e.multa | currency: 'BRL') : '—' }}</td>
            </tr>
          } @empty {
            <tr><td colspan="6">Nenhum empréstimo para este aluno.</td></tr>
          }
        </tbody>
      </table>
    }
  `,
})
export class AlunoDetalhe implements OnInit {
  private service = inject(AlunoService);
  private rota = inject(ActivatedRoute);

  aluno = signal<Aluno | null>(null);
  emprestimos = signal<Emprestimo[]>([]);
  erros = signal<string[]>([]);

  ngOnInit(): void {
    const id = Number(this.rota.snapshot.paramMap.get('id'));

    // Busca o aluno e os empréstimos dele em paralelo
    forkJoin({
      aluno: this.service.obter(id),
      emprestimos: this.service.listarEmprestimos(id),
    }).subscribe({
      next: ({ aluno, emprestimos }) => {
        this.aluno.set(aluno);
        this.emprestimos.set(emprestimos);
      },
      error: (erro) => this.erros.set(extrairErros(erro)),
    });
  }
}
