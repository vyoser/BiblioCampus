import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../config';
import { Emprestimo, EmprestimoEntrada } from '../modelos/modelos';

@Injectable({ providedIn: 'root' })
export class EmprestimoService {
  private http = inject(HttpClient);
  private url = `${API_URL}/emprestimos`;

  listar(): Observable<Emprestimo[]> {
    return this.http.get<Emprestimo[]>(this.url);
  }

  obter(id: number): Observable<Emprestimo> {
    return this.http.get<Emprestimo>(`${this.url}/${id}`);
  }

  criar(dados: EmprestimoEntrada): Observable<Emprestimo> {
    return this.http.post<Emprestimo>(this.url, dados);
  }

  atualizar(id: number, dados: EmprestimoEntrada): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, dados);
  }

  /** Registra a devolução com a data de hoje. */
  devolver(id: number): Observable<Emprestimo> {
    return this.http.post<Emprestimo>(`${this.url}/${id}/devolucao`, {});
  }

  excluir(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
