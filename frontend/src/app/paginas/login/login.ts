import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { CaixaErros } from '../../componentes/caixa-erros';
import { AuthService } from '../../servicos/auth.service';
import { extrairErros } from '../../servicos/erros';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, CaixaErros],
  template: `
    <div class="login-pagina">
      <form class="cartao login-cartao" [formGroup]="form" (ngSubmit)="entrar()">
        <h1>BiblioCampus</h1>
        <p class="subtitulo">Biblioteca universitária</p>

        <label
          >Usuário
          <input formControlName="login" autocomplete="username" />
        </label>
        <label
          >Senha
          <input type="password" formControlName="senha" autocomplete="current-password" />
        </label>

        <app-caixa-erros [erros]="erros()" />

        <button class="botao primario" type="submit" [disabled]="carregando()">
          {{ carregando() ? 'Entrando...' : 'Entrar' }}
        </button>
      </form>
    </div>
  `,
})
export class Login {
  private auth = inject(AuthService);
  private router = inject(Router);

  form = inject(FormBuilder).nonNullable.group({
    login: ['', Validators.required],
    senha: ['', Validators.required],
  });

  erros = signal<string[]>([]);
  carregando = signal(false);

  entrar(): void {
    const { login, senha } = this.form.getRawValue();
    this.carregando.set(true);
    this.erros.set([]);

    this.auth.login(login, senha).subscribe({
      next: () => this.router.navigate(['/emprestimos']),
      error: (erro) => {
        this.erros.set(extrairErros(erro));
        this.carregando.set(false);
      },
    });
  }
}
