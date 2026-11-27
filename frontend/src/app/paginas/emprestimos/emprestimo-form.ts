import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Observable, forkJoin } from 'rxjs';
import { CaixaErros } from '../../componentes/caixa-erros';
import { Aluno, EmprestimoEntrada, Livro } from '../../modelos/modelos';
import { AlunoService } from '../../servicos/aluno.service';
import { EmprestimoService } from '../../servicos/emprestimo.service';
import { extrairErros, paraInputData } from '../../servicos/erros';
import { LivroService } from '../../servicos/livro.service';

@Component({
  selector: 'app-emprestimo-form',
  imports: [ReactiveFormsModule, RouterLink, CaixaErros],
  template: `
    <h2>{{ id ? 'Editar empréstimo' : 'Novo empréstimo' }}</h2>

    <form class="cartao formulario" [formGroup]="form" (ngSubmit)="salvar()">
      <!-- As listas vêm da API (nada de dado fixo na tela) -->
      <label
        >Aluno
        <select formControlName="alunoId">
          <option [ngValue]="null">Selecione...</option>
          @for (a of alunos(); track a.id) {
            <option [ngValue]="a.id">{{ a.nome }} (RA {{ a.ra }})</option>
          }
        </select>
      </label>
      <label
        >Livro
        <select formControlName="livroId">
          <option [ngValue]="null">Selecione...</option>
          @for (l of livros(); track l.id) {
            <option [ngValue]="l.id">{{ l.titulo }} ({{ l.exemplaresDisponiveis }} disponível)</option>
          }
        </select>
      </label>

      <label>Data do empréstimo <input type="date" formControlName="dataEmprestimo" /></label>
      <label>Devolver até (máx. 14 dias) <input type="date" formControlName="dataPrevistaDevolucao" /></label>
      <label
        >Devolvido em (deixe vazio se ainda está com o aluno)
        <input type="date" formControlName="dataDevolucao"
      /></label>
      <label>Observação <textarea formControlName="observacao" rows="2"></textarea></label>

      <app-caixa-erros [erros]="erros()" />

      <div class="acoes">
        <button class="botao primario" type="submit" [disabled]="salvando()">Salvar</button>
        <a class="botao" routerLink="/emprestimos">Cancelar</a>
      </div>
    </form>
  `,
})
export class EmprestimoForm implements OnInit {
  private service = inject(EmprestimoService);
  private alunoService = inject(AlunoService);
  private livroService = inject(LivroService);
  private rota = inject(ActivatedRoute);
  private router = inject(Router);

  id: number | null = null;
  alunos = signal<Aluno[]>([]);
  livros = signal<Livro[]>([]);
  erros = signal<string[]>([]);
  salvando = signal(false);

  form = inject(FormBuilder).group({
    alunoId: [null as number | null],
    livroId: [null as number | null],
    dataEmprestimo: [null as string | null],
    dataPrevistaDevolucao: [null as string | null],
    dataDevolucao: [null as string | null],
    observacao: [null as string | null],
  });

  ngOnInit(): void {
    forkJoin({ alunos: this.alunoService.listar(), livros: this.livroService.listar() }).subscribe({
      next: ({ alunos, livros }) => {
        this.alunos.set(alunos);
        this.livros.set(livros);
      },
      error: (erro) => this.erros.set(extrairErros(erro)),
    });

    const parametro = this.rota.snapshot.paramMap.get('id');
    if (!parametro) {
      // Novo empréstimo: já sugere hoje e o prazo padrão de 14 dias
      const hoje = new Date();
      const prazo = new Date();
      prazo.setDate(hoje.getDate() + 14);
      this.form.patchValue({ dataEmprestimo: this.formatar(hoje), dataPrevistaDevolucao: this.formatar(prazo) });
      return;
    }

    this.id = Number(parametro);
    this.service.obter(this.id).subscribe({
      next: (e) =>
        this.form.patchValue({
          ...e,
          dataEmprestimo: paraInputData(e.dataEmprestimo),
          dataPrevistaDevolucao: paraInputData(e.dataPrevistaDevolucao),
          dataDevolucao: paraInputData(e.dataDevolucao),
        }),
      error: (erro) => this.erros.set(extrairErros(erro)),
    });
  }

  salvar(): void {
    const valores = this.form.getRawValue();
    // <input type="date"> vazio vira "" — a API espera null
    const dados: EmprestimoEntrada = {
      ...valores,
      dataEmprestimo: valores.dataEmprestimo || null,
      dataPrevistaDevolucao: valores.dataPrevistaDevolucao || null,
      dataDevolucao: valores.dataDevolucao || null,
      observacao: valores.observacao || null,
    };

    this.salvando.set(true);
    this.erros.set([]);

    const requisicao: Observable<unknown> = this.id
      ? this.service.atualizar(this.id, dados)
      : this.service.criar(dados);

    requisicao.subscribe({
      next: () => this.router.navigate(['/emprestimos']),
      error: (erro) => {
        this.erros.set(extrairErros(erro));
        this.salvando.set(false);
      },
    });
  }

  /** Data local no formato do <input type="date"> (aaaa-mm-dd). */
  private formatar(data: Date): string {
    const mes = String(data.getMonth() + 1).padStart(2, '0');
    const dia = String(data.getDate()).padStart(2, '0');
    return `${data.getFullYear()}-${mes}-${dia}`;
  }
}
