import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../config';
import { Aluno, AlunoEntrada, Emprestimo } from '../modelos/modelos';

@Injectable({ providedIn: 'root' })
export class AlunoService {
  private http = inject(HttpClient);
  private url = `${API_URL}/alunos`;

  listar(): Observable<Aluno[]> {
    return this.http.get<Aluno[]>(this.url);
  }

  obter(id: number): Observable<Aluno> {
    return this.http.get<Aluno>(`${this.url}/${id}`);
  }

  /** Relacionamento 1:N — empréstimos de um aluno. */
  listarEmprestimos(id: number): Observable<Emprestimo[]> {
    return this.http.get<Emprestimo[]>(`${this.url}/${id}/emprestimos`);
  }

  criar(dados: AlunoEntrada): Observable<Aluno> {
    return this.http.post<Aluno>(this.url, dados);
  }

  atualizar(id: number, dados: AlunoEntrada): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, dados);
  }

  excluir(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
