import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { CaixaErros } from '../../componentes/caixa-erros';
import { AlunoEntrada } from '../../modelos/modelos';
import { AlunoService } from '../../servicos/aluno.service';
import { extrairErros, paraInputData } from '../../servicos/erros';

/** Mesma tela para cadastrar (/alunos/novo) e editar (/alunos/:id/editar). */
@Component({
  selector: 'app-aluno-form',
  imports: [ReactiveFormsModule, RouterLink, CaixaErros],
  template: `
    <h2>{{ id ? 'Editar aluno' : 'Novo aluno' }}</h2>

    <form class="cartao formulario" [formGroup]="form" (ngSubmit)="salvar()">
      <label>Nome <input formControlName="nome" /></label>
      <label>RA <input formControlName="ra" placeholder="8 números" /></label>
      <label>CPF <input formControlName="cpf" placeholder="000.000.000-00" /></label>
      <label>Validade da carteirinha <input type="date" formControlName="validadeCarteirinha" /></label>
      <label>E-mail (opcional) <input formControlName="email" placeholder="nome@aluno.edu.br" /></label>

      <!-- As validações são feitas pela API (biblioteca BiblioCampus.Validacao); os erros 400 aparecem aqui -->
      <app-caixa-erros [erros]="erros()" />

      <div class="acoes">
        <button class="botao primario" type="submit" [disabled]="salvando()">Salvar</button>
        <a class="botao" routerLink="/alunos">Cancelar</a>
      </div>
    </form>
  `,
})
export class AlunoForm implements OnInit {
  private service = inject(AlunoService);
  private rota = inject(ActivatedRoute);
  private router = inject(Router);

  id: number | null = null;
  erros = signal<string[]>([]);
  salvando = signal(false);

  form = inject(FormBuilder).group({
    nome: [''],
    ra: [''],
    cpf: [''],
    validadeCarteirinha: [null as string | null],
    email: [null as string | null],
  });

  ngOnInit(): void {
    const parametro = this.rota.snapshot.paramMap.get('id');
    if (!parametro) return;

    this.id = Number(parametro);
    this.service.obter(this.id).subscribe({
      next: (a) =>
        this.form.patchValue({ ...a, validadeCarteirinha: paraInputData(a.validadeCarteirinha) }),
      error: (erro) => this.erros.set(extrairErros(erro)),
    });
  }

  salvar(): void {
    const valores = this.form.getRawValue();
    // <input type="date"> vazio vira "" — a API espera null
    const dados: AlunoEntrada = {
      nome: valores.nome ?? '',
      ra: valores.ra ?? '',
      cpf: valores.cpf ?? '',
      validadeCarteirinha: valores.validadeCarteirinha || null,
      email: valores.email || null,
    };

    this.salvando.set(true);
    this.erros.set([]);

    const requisicao: Observable<unknown> = this.id
      ? this.service.atualizar(this.id, dados)
      : this.service.criar(dados);

    requisicao.subscribe({
      next: () => this.router.navigate(['/alunos']),
      error: (erro) => {
        this.erros.set(extrairErros(erro));
        this.salvando.set(false);
      },
    });
  }
}
