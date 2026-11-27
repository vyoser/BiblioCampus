import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { API_URL } from '../config';
import { Token } from '../modelos/modelos';

const CHAVE_STORAGE = 'bibliocampus.sessao';

/** Cuida do login, guarda o token no navegador e sabe se o usuário está logado. */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  private sessao = signal<Token | null>(this.lerSessao());

  /** Nome do usuário logado (ou null). */
  readonly nomeUsuario = computed(() => this.sessao()?.nome ?? null);

  login(login: string, senha: string): Observable<Token> {
    return this.http.post<Token>(`${API_URL}/auth/login`, { login, senha }).pipe(
      tap((token) => {
        localStorage.setItem(CHAVE_STORAGE, JSON.stringify(token));
        this.sessao.set(token);
      }),
    );
  }

  logout(): void {
    localStorage.removeItem(CHAVE_STORAGE);
    this.sessao.set(null);
    this.router.navigate(['/login']);
  }

  /** Token válido (não expirado) ou null. Usado pelo interceptor. */
  token(): string | null {
    const sessao = this.sessao();
    if (!sessao) return null;
    if (new Date(sessao.expiraEm).getTime() <= Date.now()) return null;
    return sessao.token;
  }

  estaLogado(): boolean {
    return this.token() !== null;
  }

  private lerSessao(): Token | null {
    try {
      const texto = localStorage.getItem(CHAVE_STORAGE);
      return texto ? (JSON.parse(texto) as Token) : null;
    } catch {
      return null;
    }
  }
}
