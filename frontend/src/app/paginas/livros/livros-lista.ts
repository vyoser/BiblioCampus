import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CaixaErros } from '../../componentes/caixa-erros';
import { Livro } from '../../modelos/modelos';
import { extrairErros } from '../../servicos/erros';
import { LivroService } from '../../servicos/livro.service';

@Component({
  selector: 'app-livros-lista',
  imports: [RouterLink, CaixaErros],
  template: `
    <div class="cabecalho-pagina">
      <h2>Acervo de livros</h2>
      <a class="botao primario" routerLink="/livros/novo">+ Novo livro</a>
    </div>

    <app-caixa-erros [erros]="erros()" />

    <table class="tabela">
      <thead>
        <tr>
          <th>Título</th>
          <th>Autor</th>
          <th>ISBN</th>
          <th>Exemplares</th>
          <th>Disponíveis</th>
          <th></th>
        </tr>
      </thead>
      <tbody>
        @for (l of livros(); track l.id) {
          <tr>
            <td>{{ l.titulo }}</td>
            <td>{{ l.autor }}</td>
            <td>{{ l.isbn }}</td>
            <td>{{ l.quantidadeExemplares }}</td>
            <td>
              <span class="etiqueta" [attr.data-status]="l.exemplaresDisponiveis > 0 ? 'Disponível' : 'Esgotado'">
                {{ l.exemplaresDisponiveis }} de {{ l.quantidadeExemplares }}
              </span>
            </td>
            <td class="acoes">
              <a class="botao" [routerLink]="['/livros', l.id, 'editar']">Editar</a>
              <button class="botao perigo" (click)="excluir(l)">Excluir</button>
            </td>
          </tr>
        } @empty {
          <tr><td colspan="6">Nenhum livro cadastrado.</td></tr>
        }
      </tbody>
    </table>
  `,
})
export class LivrosLista implements OnInit {
  private service = inject(LivroService);

  livros = signal<Livro[]>([]);
  erros = signal<string[]>([]);

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.service.listar().subscribe({
      next: (lista) => this.livros.set(lista),
      error: (erro) => this.erros.set(extrairErros(erro)),
    });
  }

  excluir(l: Livro): void {
    if (!confirm(`Excluir o livro "${l.titulo}"?`)) return;
    this.erros.set([]);
    this.service.excluir(l.id).subscribe({
      next: () => this.carregar(),
      error: (erro) => this.erros.set(extrairErros(erro)),
    });
  }
}
