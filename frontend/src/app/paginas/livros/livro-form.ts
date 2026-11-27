import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { CaixaErros } from '../../componentes/caixa-erros';
import { LivroEntrada } from '../../modelos/modelos';
import { extrairErros } from '../../servicos/erros';
import { LivroService } from '../../servicos/livro.service';

@Component({
  selector: 'app-livro-form',
  imports: [ReactiveFormsModule, RouterLink, CaixaErros],
  template: `
    <h2>{{ id ? 'Editar livro' : 'Novo livro' }}</h2>

    <form class="cartao formulario" [formGroup]="form" (ngSubmit)="salvar()">
      <label>ISBN-13 <input formControlName="isbn" placeholder="978-85-0000-000-0" /></label>
      <label>Título <input formControlName="titulo" /></label>
      <label>Autor <input formControlName="autor" /></label>
      <label>Quantidade de exemplares <input type="number" formControlName="quantidadeExemplares" /></label>

      <app-caixa-erros [erros]="erros()" />

      <div class="acoes">
        <button class="botao primario" type="submit" [disabled]="salvando()">Salvar</button>
        <a class="botao" routerLink="/livros">Cancelar</a>
      </div>
    </form>
  `,
})
export class LivroForm implements OnInit {
  private service = inject(LivroService);
  private rota = inject(ActivatedRoute);
  private router = inject(Router);

  id: number | null = null;
  erros = signal<string[]>([]);
  salvando = signal(false);

  form = inject(FormBuilder).group({
    isbn: [''],
    titulo: [''],
    autor: [''],
    quantidadeExemplares: [null as number | null],
  });

  ngOnInit(): void {
    const parametro = this.rota.snapshot.paramMap.get('id');
    if (!parametro) return;

    this.id = Number(parametro);
    this.service.obter(this.id).subscribe({
      next: (l) => this.form.patchValue(l),
      error: (erro) => this.erros.set(extrairErros(erro)),
    });
  }

  salvar(): void {
    const dados = this.form.getRawValue() as LivroEntrada;
    this.salvando.set(true);
    this.erros.set([]);

    const requisicao: Observable<unknown> = this.id
      ? this.service.atualizar(this.id, dados)
      : this.service.criar(dados);

    requisicao.subscribe({
      next: () => this.router.navigate(['/livros']),
      error: (erro) => {
        this.erros.set(extrairErros(erro));
        this.salvando.set(false);
      },
    });
  }
}
