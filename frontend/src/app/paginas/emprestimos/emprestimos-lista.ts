import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CaixaErros } from '../../componentes/caixa-erros';
import { Emprestimo } from '../../modelos/modelos';
import { EmprestimoService } from '../../servicos/emprestimo.service';
import { extrairErros } from '../../servicos/erros';

@Component({
  selector: 'app-emprestimos-lista',
  imports: [RouterLink, DatePipe, CurrencyPipe, CaixaErros],
  template: `
    <div class="cabecalho-pagina">
      <h2>Empréstimos</h2>
      <a class="botao primario" routerLink="/emprestimos/novo">+ Novo empréstimo</a>
    </div>

    <div class="filtros">
      <label
        >Status
        <select (change)="filtroStatus.set($any($event.target).value)">
          <option value="">Todos</option>
          <option>Em andamento</option>
          <option>Atrasado</option>
          <option>Devolvido no prazo</option>
          <option>Devolvido com atraso</option>
        </select>
      </label>
    </div>

    <app-caixa-erros [erros]="erros()" />

    <table class="tabela">
      <thead>
        <tr>
          <th>Aluno</th>
          <th>Livro</th>
          <th>Empréstimo</th>
          <th>Devolver até</th>
          <th>Devolvido em</th>
          <th>Status</th>
          <th>Multa</th>
          <th></th>
        </tr>
      </thead>
      <tbody>
        @for (e of filtrados(); track e.id) {
          <tr>
            <td><a [routerLink]="['/alunos', e.alunoId]">{{ e.alunoNome }}</a></td>
            <td>{{ e.livroTitulo }}</td>
            <td>{{ e.dataEmprestimo | date: 'dd/MM/yyyy' }}</td>
            <td>{{ e.dataPrevistaDevolucao | date: 'dd/MM/yyyy' }}</td>
            <td>{{ e.dataDevolucao ? (e.dataDevolucao | date: 'dd/MM/yyyy') : '—' }}</td>
            <td><span class="etiqueta" [attr.data-status]="e.status">{{ e.status }}</span></td>
            <td>{{ e.multa > 0 ? (e.multa | currency: 'BRL') : '—' }}</td>
            <td class="acoes">
              @if (!e.dataDevolucao) {
                <button class="botao primario" (click)="devolver(e)">Devolver</button>
              }
              <a class="botao" [routerLink]="['/emprestimos', e.id, 'editar']">Editar</a>
              <button class="botao perigo" (click)="excluir(e)">Excluir</button>
            </td>
          </tr>
        } @empty {
          <tr><td colspan="8">Nenhum empréstimo encontrado.</td></tr>
        }
      </tbody>
    </table>
  `,
})
export class EmprestimosLista implements OnInit {
  private service = inject(EmprestimoService);

  emprestimos = signal<Emprestimo[]>([]);
  erros = signal<string[]>([]);
  filtroStatus = signal('');

  filtrados = computed(() => {
    const status = this.filtroStatus();
    return status ? this.emprestimos().filter((e) => e.status === status) : this.emprestimos();
  });

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.service.listar().subscribe({
      next: (lista) => this.emprestimos.set(lista),
      error: (erro) => this.erros.set(extrairErros(erro)),
    });
  }

  devolver(e: Emprestimo): void {
    if (!confirm(`Registrar a devolução de "${e.livroTitulo}" por ${e.alunoNome} hoje?`)) return;
    this.erros.set([]);
    this.service.devolver(e.id).subscribe({
      next: () => this.carregar(),
      error: (erro) => this.erros.set(extrairErros(erro)),
    });
  }

  excluir(e: Emprestimo): void {
    if (!confirm(`Excluir o empréstimo de "${e.livroTitulo}"?`)) return;
    this.erros.set([]);
    this.service.excluir(e.id).subscribe({
      next: () => this.carregar(),
      error: (erro) => this.erros.set(extrairErros(erro)),
    });
  }
}
