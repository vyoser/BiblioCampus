import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CaixaErros } from '../../componentes/caixa-erros';
import { Aluno } from '../../modelos/modelos';
import { AlunoService } from '../../servicos/aluno.service';
import { extrairErros } from '../../servicos/erros';

@Component({
  selector: 'app-alunos-lista',
  imports: [RouterLink, DatePipe, CaixaErros],
  template: `
    <div class="cabecalho-pagina">
      <h2>Alunos</h2>
      <a class="botao primario" routerLink="/alunos/novo">+ Novo aluno</a>
    </div>

    <app-caixa-erros [erros]="erros()" />

    @if (carregando()) {
      <p>Carregando...</p>
    } @else {
      <table class="tabela">
        <thead>
          <tr>
            <th>Nome</th>
            <th>RA</th>
            <th>CPF</th>
            <th>E-mail</th>
            <th>Carteirinha até</th>
            <th>Em aberto</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          @for (a of alunos(); track a.id) {
            <tr>
              <td><a [routerLink]="['/alunos', a.id]">{{ a.nome }}</a></td>
              <td>{{ a.ra }}</td>
              <td>{{ a.cpf }}</td>
              <td>{{ a.email ?? '—' }}</td>
              <td>{{ a.validadeCarteirinha | date: 'dd/MM/yyyy' }}</td>
              <td>{{ a.emprestimosEmAberto }} de {{ a.totalEmprestimos }}</td>
              <td class="acoes">
                <a class="botao" [routerLink]="['/alunos', a.id]">Empréstimos</a>
                <a class="botao" [routerLink]="['/alunos', a.id, 'editar']">Editar</a>
                <button class="botao perigo" (click)="excluir(a)">Excluir</button>
              </td>
            </tr>
          } @empty {
            <tr><td colspan="7">Nenhum aluno cadastrado.</td></tr>
          }
        </tbody>
      </table>
    }
  `,
})
export class AlunosLista implements OnInit {
  private service = inject(AlunoService);

  alunos = signal<Aluno[]>([]);
  erros = signal<string[]>([]);
  carregando = signal(true);

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.service.listar().subscribe({
      next: (lista) => {
        this.alunos.set(lista);
        this.carregando.set(false);
      },
      error: (erro) => {
        this.erros.set(extrairErros(erro));
        this.carregando.set(false);
      },
    });
  }

  excluir(a: Aluno): void {
    if (!confirm(`Excluir o aluno ${a.nome}?`)) return;
    this.erros.set([]);
    this.service.excluir(a.id).subscribe({
      next: () => this.carregar(),
      error: (erro) => this.erros.set(extrairErros(erro)), // ex.: "possui 3 empréstimo(s) no histórico"
    });
  }
}
